namespace FlashConnect.Entities
{
    //充值订单流水记录·2026-5-29
    public class TopUpOrderRecords:BaseEntity
    {
        //主键id使用，baseentity的id
        public string? AccountId { get; set; }//用户id
        public string? TopUpAmount { get; set; }//充值金额
        public string? PackageId { get; set; }//套餐id
       
        public string? Status { get; set; }//充值状态,Pending -待处理，Success-成功，Failed-失败,2026-3-18
        public DateTime? TopUpTime { get; set; }//充值时间
    }
}
