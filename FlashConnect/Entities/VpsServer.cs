namespace FlashConnect.Entities
{
    public class VpsServer : BaseEntity
    {
        // 基本信息
        public string? ServerName { get; set; }    // 香港1号机
        public string? Country { get; set; }       // 香港/美国/日本（展示用）

        // SSH 连接信息
        public string? Host { get; set; }          // IP 或域名
        public int SshPort { get; set; } = 22;
        public string? SshUser { get; set; }
        public string? SshPassword { get; set; }
        public string? WireGuardInterface { get; set; } = "wg0";

        // WireGuard 服务器配置（所有用户共享）
        public string? ServerPublicKey { get; set; } // VPS 服务器公钥
        public string? ServerPrivateKey { get; set; } // VPS 服务器私钥（生成 wg0.conf 时使用）
        public string? Endpoint { get; set; }        // 连接端点
        public string? Port { get; set; }            // 端口 51820
        public string? Subnet { get; set; }          // 客户端 IP 网段，如 10.0.0.0/24
        public string? DNS { get; set; }             // DNS，如 8.8.8.8
        public string? AllowedIPs { get; set; }      // 允许的 IP，如 0.0.0.0/0

        // 关联
        public List<PackageCategory> PackageCategories { get; set; } = new();
        /// <summary>此 VPS 上的所有预制槽位（初始化时生成 253 条）</summary>
        public List<WireGuardSlot>? WireGuardSlotsList { get; set; }

        // 状态
        public bool IsOnline { get; set; }
    }
}
