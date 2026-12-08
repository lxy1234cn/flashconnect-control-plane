using FlashConnect.Entities;
using FlashConnect.Interfaces;
using FlashConnect.IRepositories;
using FlashConnect.Models;

namespace FlashConnect.Services
{
    public class TopUpService : ITopUpService
    {
        private readonly ITopUpOrderRecordsRepository _orderRepo;
        private readonly IAccountTopUpRepository _accountTopUpRepo;
        private readonly IPackageCategoryRepository _packageRepo;
        private readonly IIdGenService _idGenService;

        public TopUpService(
            ITopUpOrderRecordsRepository orderRepo,
            IAccountTopUpRepository accountTopUpRepo,
            IPackageCategoryRepository packageRepo,
            IIdGenService idGenService)
        {
            _orderRepo = orderRepo;
            _accountTopUpRepo = accountTopUpRepo;
            _packageRepo = packageRepo;
            _idGenService = idGenService;
        }

        public Task<string?> CreateOrderAsync(string accountId, string packageId)
            => throw new NotSupportedException("下单接口暂未实现");

        public Task<bool> HandleCallbackAsync(string outTradeNo, string status)
            => throw new NotSupportedException("支付回调处理暂未实现");

        public Task<List<TopUpOrderRecords>> GetHistoryAsync(string accountId)
            => throw new NotSupportedException("用户订单历史接口暂未实现");

        // ===== 管理员：订单管理 =====

        public async Task<List<AccountTopUp>> GetAllTopUpsAsync()
            => await _accountTopUpRepo.GetAllAsync();

        public async Task<List<TopUpOrderRecords>> GetAllOrdersAsync()
            => await _orderRepo.GetAllAsync();

        public async Task<TopUpOrderRecords?> GetOrderDetailAsync(string id)
            => await _orderRepo.GetByIdAsync(id);

        public async Task<string?> MarkAsPaidAsync(string orderId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null)
                return "订单不存在";
            if (order.Status != "Pending")
                return "只能标记待处理的订单";

            // 更新订单状态
            order.Status = "Success";
            order.TopUpTime = DateTime.UtcNow;
            await _orderRepo.UpdateByIdAsync(orderId, order);

            // 查套餐，算天数
            var pkg = await _packageRepo.GetByIdAsync(order.PackageId!);
            if (pkg == null)
                return "关联的套餐不存在";

            var days = pkg.PackageType switch
            {
                "一周" => 7,
                "月" => 30,
                "季" => 90,
                "年" => 365,
                _ => 30
            };

            // 按约定 AccountTopUp.id == Account.id
            var topUp = await _accountTopUpRepo.GetByIdAsync(order.AccountId!);
            if (topUp == null)
            {
                topUp = new AccountTopUp
                {
                    id = order.AccountId,
                    AllCost = "0.00",
                    PackageId = order.PackageId,
                    ExpireDate = null,
                    isDelete = false
                };
                await _accountTopUpRepo.AddAsync(topUp);
            }

            // 计算新过期时间：未过期则累加，已过期则从今天起算
            var now = DateTime.UtcNow;
            var baseDate = topUp.ExpireDate.HasValue && topUp.ExpireDate.Value > now
                ? topUp.ExpireDate.Value
                : now;
            topUp.ExpireDate = baseDate.AddDays(days);
            topUp.PackageId = order.PackageId;

            // 累加金额
            if (decimal.TryParse(order.TopUpAmount, out var amount))
            {
                var currentCost = decimal.TryParse(topUp.AllCost, out var c) ? c : 0;
                topUp.AllCost = (currentCost + amount).ToString("F2");
            }

            await _accountTopUpRepo.UpdateByIdAsync(topUp.id!, topUp);
            await _orderRepo.SaveChangesAsync();
            return null; // 成功
        }

        // ===== 用户端 =====

        public async Task<SubscriptionResponse?> GetSubscriptionAsync(string userId)
        {
            var topUp = await _accountTopUpRepo.GetByIdAsync(userId);
            if (topUp == null)
                return new SubscriptionResponse { HasSubscription = false };

            var pkg = !string.IsNullOrEmpty(topUp.PackageId)
                ? await _packageRepo.GetByIdAsync(topUp.PackageId)
                : null;

            var now = DateTime.UtcNow;
            var expired = !topUp.ExpireDate.HasValue || topUp.ExpireDate.Value <= now;
            var daysRemaining = topUp.ExpireDate.HasValue
                ? Math.Max(0, (int)(topUp.ExpireDate.Value - now).TotalDays)
                : 0;

            return new SubscriptionResponse
            {
                HasSubscription = !expired,
                PackageId = topUp.PackageId,
                PackageName = pkg?.PackageName,
                ExpireDate = topUp.ExpireDate,
                Expired = expired,
                DaysRemaining = daysRemaining
            };
        }
    }
}
