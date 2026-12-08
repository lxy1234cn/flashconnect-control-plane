using FlashConnect.Entities;

namespace FlashConnect.IRepositories
{
    /// <summary>
    /// WireGuard 预制槽位仓储
    /// </summary>
    public interface IWireGuardSlotRepository : IRepositoryBase<WireGuardSlot>
    {
        /// <summary>查用户在指定 VPS 上有没有已分配的槽位</summary>
        Task<WireGuardSlot?> GetByUserAndServerAsync(string userId, string vpsServerId);

        /// <summary>找一个空闲槽位（非原子，仅用于查询）</summary>
        Task<WireGuardSlot?> FindFreeSlotAsync(string vpsServerId);

        /// <summary>原子分配：尝试占用一个空闲槽位，返回被占用的槽位，null 表示无空闲</summary>
        Task<WireGuardSlot?> TryAssignFreeSlotAsync(string vpsServerId, string userId);

        /// <summary>查指定 VPS 下所有槽位</summary>
        Task<List<WireGuardSlot>> GetByServerIdAsync(string vpsServerId);

        /// <summary>查所有心跳超时的槽位（LastHeartbeat < cutoff）</summary>
        Task<List<WireGuardSlot>> GetExpiredSlotsAsync(DateTime cutoff);
    }
}
