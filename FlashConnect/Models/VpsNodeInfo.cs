namespace FlashConnect.Models
{
    /// <summary>
    /// 返给 App 的 VPS 节点列表（不涉及槽位分配）
    /// </summary>
    public class VpsNodeInfo
    {
        public string Id { get; set; } = "";
        public string? NodeName { get; set; }
        public string? Country { get; set; }
        public string? Endpoint { get; set; }
    }
}
