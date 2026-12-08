using FlashConnect.Models;

namespace FlashConnect.Interfaces
{
    /// <summary>
    /// WireGuard 预制槽位服务
    /// </summary>
    public interface IWireGuardSlotService
    {
        /// <summary>获取用户的节点配置，vpsServerId 指定则在指定 VPS 上操作</summary>
        Task<List<NodeConfigDto>> GetUserConfigsAsync(string userId, string? vpsServerId = null);

        /// <summary>心跳续期</summary>
        Task<bool> HeartbeatAsync(string slotId);

        /// <summary>手动释放指定槽位（用户断开连接时调用）</summary>
        Task<bool> ReleaseSlotAsync(string slotId, string userId);

        /// <summary>释放超时槽位（后台定时任务调用）</summary>
        Task<int> ReleaseExpiredSlotsAsync();

        /// <summary>初始化 VPS 的 253 个槽位（管理员调用）</summary>
        Task<string> InitializeVpsSlotsAsync(string vpsServerId);
    }
}
