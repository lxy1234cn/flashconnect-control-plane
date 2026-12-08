using FlashConnect.Entities;
using FlashConnect.Models;

namespace FlashConnect.Interfaces
{
    public interface ITopUpService
    {
        // ===== 用户端（本次暂不实现） =====
        Task<string?> CreateOrderAsync(string accountId, string packageId);
        Task<bool> HandleCallbackAsync(string outTradeNo, string status);
        Task<List<TopUpOrderRecords>> GetHistoryAsync(string accountId);

        // ===== 管理员：订单管理 =====
        Task<List<AccountTopUp>> GetAllTopUpsAsync();
        Task<List<TopUpOrderRecords>> GetAllOrdersAsync();
        Task<TopUpOrderRecords?> GetOrderDetailAsync(string id);
        Task<string?> MarkAsPaidAsync(string orderId); // null=成功, string=错误

        // ===== 用户端 =====
        Task<SubscriptionResponse?> GetSubscriptionAsync(string userId);
    }
}
