namespace FlashConnect.Models
{
    /// <summary>
    /// 返回给 App 的节点配置
    /// 由 VpsServer 共享字段 + WireGuardSlot 独有字段拼接而成
    /// </summary>
    public class NodeConfigDto
    {
        public string Id { get; set; } = "";
        public string? NodeName { get; set; }
        public string? Protocol { get; set; } = "wireguard";
        public string? PrivateKey { get; set; }      // 客户端私钥 → WireGuardSlot
        public string? PublicKey { get; set; }       // 服务端公钥 → VpsServer
        public string? Endpoint { get; set; }        // → VpsServer
        public string? Port { get; set; }            // → VpsServer
        public string? Address { get; set; }         // 客户端 IP → WireGuardSlot.ClientIP/32
        public string? Dns { get; set; }             // → VpsServer
        public string? AllowedIPs { get; set; }      // → VpsServer
        public string? VpsAddress { get; set; }      // → VpsServer.Country
    }
}
