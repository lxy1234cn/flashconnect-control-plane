using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FlashConnect.Entities;
using FlashConnect.Interfaces;
using FlashConnect.Models;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/user")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ITopUpService _topUpService;

        public UserController(IAccountService accountService, ITopUpService topUpService)
        {
            _accountService = accountService;
            _topUpService = topUpService;
        }

        [HttpGet("profile")]
        public async Task<ApiResponse<Account>> GetProfile()
        {
            var userId = User.FindFirst("userId")?.Value;
            if (userId == null)
                return ApiResponse<Account>.Fail("未登录", 401);

            var user = await _accountService.GetProfileAsync(userId);
            if (user == null)
                return ApiResponse<Account>.Fail("用户不存在", 404);

            return ApiResponse<Account>.Ok(user);
        }

        [HttpPost("bind-email")]
        public async Task<ApiResponse<string>> BindEmail([FromBody] BindEmailRequest request)
        {
            var userId = User.FindFirst("userId")?.Value;
            if (userId == null)
                return ApiResponse<string>.Fail("未登录", 401);

            if (string.IsNullOrWhiteSpace(request.Email))
                return ApiResponse<string>.Fail("邮箱不能为空");

            var ok = await _accountService.BindEmailAsync(userId, request.Email, "");
            if (!ok)
                return ApiResponse<string>.Fail("绑定失败");

            return ApiResponse<string>.Ok("邮箱绑定成功");
        }

        [HttpGet("subscription")]
        public async Task<ApiResponse<SubscriptionResponse>> GetSubscription()
        {
            var userId = User.FindFirst("userId")?.Value;
            if (userId == null)
                return ApiResponse<SubscriptionResponse>.Fail("未登录", 401);

            var sub = await _topUpService.GetSubscriptionAsync(userId);
            if (sub == null)
                return ApiResponse<SubscriptionResponse>.Fail("获取订阅信息失败");

            return ApiResponse<SubscriptionResponse>.Ok(sub);
        }
    }
}
