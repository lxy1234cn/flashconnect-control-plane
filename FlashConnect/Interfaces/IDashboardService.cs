using FlashConnect.Models;

namespace FlashConnect.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardResponse> GetAsync();
    }
}
