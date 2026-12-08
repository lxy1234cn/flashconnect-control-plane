using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using FlashConnect.Configers;
using FlashConnect.Entities;
using FlashConnect.Interfaces;
using FlashConnect.IRepositories;
using System.Security.Cryptography;
using System.Text;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/pay")]
    public class PayController : ControllerBase
    {
        private readonly IOptionsMonitor<YiPayConfig> _yiConfig;
        private readonly IPackageCategoryRepository _packageRepo;
        private readonly ITopUpOrderRecordsRepository _orderRepo;
        private readonly ITopUpService _topUpService;
        private readonly IIdGenService _idGenService;

        public PayController(
            IOptionsMonitor<YiPayConfig> yiConfig,
            IPackageCategoryRepository packageRepo,
            ITopUpOrderRecordsRepository orderRepo,
            ITopUpService topUpService,
            IIdGenService idGenService)
        {
            _yiConfig = yiConfig;
            _packageRepo = packageRepo;
            _orderRepo = orderRepo;
            _topUpService = topUpService;
            _idGenService = idGenService;
        }

        /// <summary>创建支付订单 → 返回 orderId</summary>
        [Authorize]
        [HttpPost("create")]
        public async Task<ApiResponse<string>> Create([FromForm] string packageId)
        {
            var pkg = await _packageRepo.GetByIdAsync(packageId);
            if (pkg == null || pkg.isDelete)
                return ApiResponse<string>.Fail("套餐不存在");

            if (!decimal.TryParse(pkg.PackagePrice, out var money))
                return ApiResponse<string>.Fail("套餐价格异常");

            var outTradeNo = await _idGenService.NewTimeId_17lenth();
            var accountId = User.FindFirst("userId")?.Value;

            var order = new TopUpOrderRecords
            {
                id = outTradeNo,
                AccountId = accountId,
                TopUpAmount = money.ToString("0.00"),
                PackageId = packageId,
                Status = "Pending",
                TopUpTime = DateTime.UtcNow,
                isDelete = false
            };
            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveChangesAsync();

            return ApiResponse<string>.Ok(outTradeNo);
        }

        /// <summary>支付页面 — 供系统浏览器打开，自动跳转到易支付</summary>
        [HttpGet("page/{orderId}")]
        public async Task<ContentResult> Page(string orderId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null || order.Status != "Pending")
                return new ContentResult
                {
                    Content = "<html><body><h3>订单不存在或已支付</h3></body></html>",
                    ContentType = "text/html;charset=utf-8"
                };

            var pkg = await _packageRepo.GetByIdAsync(order.PackageId!);
            var config = _yiConfig.CurrentValue;

            var parameters = new Dictionary<string, string>
            {
                { "pid", config.Pid },
                { "type", "alipay" },
                { "out_trade_no", order.id! },
                { "notify_url", config.NotifyUrl },
                { "return_url", config.ReturnUrl },
                { "name", pkg?.PackageName ?? order.PackageId! },
                { "money", order.TopUpAmount! }
            };

            var sign = GenerateSign(parameters, config.Key);
            parameters.Add("sign", sign);
            parameters.Add("sign_type", "MD5");

            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><head><meta charset='utf-8'>");
            sb.Append("<meta name='viewport' content='width=device-width,initial-scale=1.0'>");
            sb.Append("<title>正在跳转支付</title>");
            sb.Append("<style>");
            sb.Append("body{font-family:-apple-system,'Segoe UI',sans-serif;display:flex;justify-content:center;align-items:center;min-height:100vh;margin:0;padding:20px;background:#f5f5f5;color:#333}");
            sb.Append(".card{background:#fff;border-radius:12px;padding:32px 24px;max-width:400px;width:100%;text-align:center;box-shadow:0 2px 16px rgba(0,0,0,.08)}");
            sb.Append(".btn{display:inline-block;padding:12px 32px;background:#4361ee;color:#fff;border:none;border-radius:8px;font-size:16px;cursor:pointer;text-decoration:none;margin-top:16px}");
            sb.Append(".btn:hover{background:#3651d4}");
            sb.Append(".note{font-size:13px;color:#999;margin-top:12px}");
            sb.Append("</style>");
            sb.Append("</head><body>");
            sb.Append("<div class='card'>");
            sb.Append("<div style='font-size:48px;margin-bottom:12px'>💳</div>");
            sb.Append("<h2 style='font-size:18px;margin:0 0 4px'>支付订单</h2>");
            sb.Append($"<p style='font-size:14px;color:#666;margin:0 0 4px'>{pkg?.PackageName ?? "套餐"}</p>");
            sb.Append($"<p style='font-size:24px;font-weight:700;color:#4361ee;margin:0 0 16px'>¥{order.TopUpAmount}</p>");
            sb.Append($"<form id='paying' action='{config.SubmitUrl}' method='post'>");
            foreach (var kv in parameters)
                sb.Append($"<input type='hidden' name='{kv.Key}' value='{kv.Value}'/>");
            sb.Append("</form>");
            sb.Append("<button class='btn' onclick='document.getElementById(\"paying\").submit()'>确认支付</button>");
            sb.Append("<p class='note'>点击上方按钮跳转到支付页面</p>");
            sb.Append("</div>");
            sb.Append("<script>setTimeout(function(){document.getElementById('paying').submit()},500);</script>");
            sb.Append("</body></html>");

            return new ContentResult
            {
                Content = sb.ToString(),
                ContentType = "text/html;charset=utf-8"
            };
        }

        /// <summary>易支付异步通知</summary>
        [HttpGet("notify")]
        public async Task<ActionResult<string>> Notify()
        {
            var request = HttpContext.Request.Query;

            string pid = request["pid"];
            string out_trade_no = request["out_trade_no"];
            string trade_status = request["trade_status"];
            string sign = request["sign"];
            string name = request["name"];
            string money = request["money"];

            if (string.IsNullOrEmpty(out_trade_no) || string.IsNullOrEmpty(sign))
                return "fail";

            var config = _yiConfig.CurrentValue;

            var dict = new Dictionary<string, string>();
            foreach (var key in request.Keys)
            {
                if (key == "sign" || key == "sign_type") continue;
                var value = request[key].ToString();
                if (!string.IsNullOrEmpty(value))
                    dict.Add(key, value);
            }

            if (GenerateSign(dict, config.Key) != sign)
                return "fail";

            if (trade_status != "TRADE_SUCCESS")
                return "fail";

            if (pid != config.Pid)
                return "fail";

            var err = await _topUpService.MarkAsPaidAsync(out_trade_no);
            if (err != null)
                return "fail";

            return "success";
        }

        /// <summary>支付成功跳转 → 重定向到成功页面</summary>
        [HttpGet("return")]
        public IActionResult Return()
        {
            return Redirect(_yiConfig.CurrentValue.ReturnUrl);
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        private static string GenerateSign(Dictionary<string, string> parameters, string key)
        {
            var filtered = parameters
                .Where(kv => kv.Key != "sign" && kv.Key != "sign_type" && !string.IsNullOrEmpty(kv.Value))
                .OrderBy(kv => kv.Key, StringComparer.Ordinal);

            var signStr = string.Join("&", filtered.Select(kv => $"{kv.Key}={kv.Value}"));
            signStr += key;

            using var md5 = MD5.Create();
            var bytes = Encoding.UTF8.GetBytes(signStr);
            var hash = md5.ComputeHash(bytes);

            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }
    }
}
