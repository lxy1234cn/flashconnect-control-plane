namespace FlashConnect.Models;

/// <summary>
/// 管理员创建/更新 VPS 的请求 DTO
/// 与 VpsServer 字段一致，但用 packageCategoryIds 替代旧的 PackageCategoryId
/// </summary>
public class VpsServerRequest
{
    public string? ServerName { get; set; }
    public string? Country { get; set; }
    public string? Host { get; set; }
    public int SshPort { get; set; } = 22;
    public string? SshUser { get; set; }
    public string? SshPassword { get; set; }
    public string? WireGuardInterface { get; set; } = "wg0";
    public string? ServerPublicKey { get; set; }
    public string? ServerPrivateKey { get; set; }
    public string? Endpoint { get; set; }
    public string? Port { get; set; }
    public string? Subnet { get; set; }
    public string? DNS { get; set; }
    public string? AllowedIPs { get; set; }
    public bool IsOnline { get; set; } = true;
    public List<string> PackageCategoryIds { get; set; } = new();
}
