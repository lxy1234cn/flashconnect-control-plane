using FlashConnect.Interfaces;
using FlashConnect.IRepositories;
using FlashConnect.Models;

namespace FlashConnect.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IAccountRepository _accountRepo;
        private readonly ITopUpOrderRecordsRepository _orderRepo;
        private readonly IAccountTopUpRepository _accountTopUpRepo;

        public DashboardService(
            IAccountRepository accountRepo,
            ITopUpOrderRecordsRepository orderRepo,
            IAccountTopUpRepository accountTopUpRepo)
        {
            _accountRepo = accountRepo;
            _orderRepo = orderRepo;
            _accountTopUpRepo = accountTopUpRepo;
        }

        public async Task<DashboardResponse> GetAsync()
        {
            var users = await _accountRepo.GetAllAsync();
            var orders = await _orderRepo.GetAllAsync();
            var topUps = await _accountTopUpRepo.GetAllAsync();
            var now = DateTime.UtcNow;
            var today = now.Date;

            return new DashboardResponse
            {
                TotalUsers = users.Count,
                TodayNewUsers = users.Count(u => u.RegisterTime?.Date == today),
                TotalOrders = orders.Count,
                SuccessOrders = orders.Count(o => o.Status == "Success"),
                TodayOrders = orders.Count(o => o.TopUpTime?.Date == today),
                TotalRevenue = orders
                    .Where(o => o.Status == "Success")
                    .Select(o => decimal.TryParse(o.TopUpAmount, out var a) ? a : 0m)
                    .Sum()
                    .ToString("F2"),
                ActiveSubscriptions = topUps.Count(t => t.ExpireDate > now)
            };
        }
    }
}
