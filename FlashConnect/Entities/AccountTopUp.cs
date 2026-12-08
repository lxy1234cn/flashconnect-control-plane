namespace FlashConnect.Entities
{
    //用户充值，汇总2026-5-29
    public class AccountTopUp:BaseEntity
    {
        //id就使用baseentity的id,作为主键
        public string? AllCost { get; set; }//累计消费
        public string? PackageId { get; set; }//当前套餐id，如果没有套餐就是null
        public DateTime? ExpireDate { get; set; }//过期时间,这个我不打算写入jwt,因为过期时间是根据套餐类型动态计算的，写入jwt后就无法修改了
    }
}
