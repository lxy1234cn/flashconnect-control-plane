namespace FlashConnect.Models
{
    public class DashboardResponse
    {
        public int TotalUsers { get; set; }              // 用户总数
        public int TodayNewUsers { get; set; }            // 今日注册
        public int TotalOrders { get; set; }              // 订单总数
        public int SuccessOrders { get; set; }            // 已支付订单
        public int TodayOrders { get; set; }              // 今日订单
        public string TotalRevenue { get; set; } = "0.00"; // 已支付金额合计
        public int ActiveSubscriptions { get; set; }      // 未过期订阅
    }
}
