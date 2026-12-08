namespace FlashConnect.Entities
{
    /// <summary>
    /// WireGuard 预制槽位 — 每台 VPS 预置 253 个（/24 子网）
    /// 管理员初始化时一次性生成，与 VPS 的 wg0.conf 一一对应。
    /// 用户连接时分配一个空闲槽位，心跳停止 40 秒后自动释放。
    /// </summary>
    public class WireGuardSlot : BaseEntity
    {
        public string? VpsServerId { get; set; }      // FK → VpsServer

        /// <summary>预制的客户端私钥（初始化时由 wg genkey 生成）</summary>
        public string? PrivateKey { get; set; }

        /// <summary>预制的客户端公钥（与 VPS wg0.conf 里的 [Peer] 对应）</summary>
        public string? PublicKey { get; set; }

        /// <summary>固定 IP，如 10.0.0.2（/24 子网内唯一）</summary>
        public string? ClientIP { get; set; }

        /// <summary>当前占用此槽位的用户 ID，null 表示空闲</summary>
        public string? AssignedUserId { get; set; }

        /// <summary>分配时间</summary>
        public DateTime? AssignedAt { get; set; }

        /// <summary>最后一次心跳时间，超时 40 秒后后台自动释放</summary>
        public DateTime? LastHeartbeat { get; set; }

        public VpsServer? VpsServer { get; set; }
    }
}
