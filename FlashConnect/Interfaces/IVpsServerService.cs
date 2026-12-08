using FlashConnect.Entities;
using FlashConnect.Models;

namespace FlashConnect.Interfaces
{
    public interface IVpsServerService
    {
        Task<List<VpsServer>> GetListAsync(string? packageId = null);
        Task<VpsServer?> GetDetailAsync(string id);
        Task<VpsServer?> CreateAsync(VpsServer server);
        Task<VpsServer?> UpdateAsync(string id, VpsServer server);
        Task<string?> DeleteAsync(string id);
        /// <summary>获取用户套餐下可用的 VPS 列表（不涉及槽位分配）</summary>
        Task<List<VpsNodeInfo>> GetAvailableForUserAsync(string userId);
    }
}
