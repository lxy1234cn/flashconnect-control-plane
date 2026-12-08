namespace FlashConnect.Entities
{
    public class PackageCategory:BaseEntity
    {
        //主键id使用baseentity的id
        public string? PackageName { get; set; }
        public string? PackageType { get; set; }//一周/月/季/年
        public string? PackageDescription { get; set; }
        public string? PackagePrice { get; set; }
        public List<VpsServer> VpsServers { get; set; } = new();//套餐包含的VPS服务器
    }
}
