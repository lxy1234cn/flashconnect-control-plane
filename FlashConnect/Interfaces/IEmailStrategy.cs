namespace FlashConnect.Interfaces
{
    public interface IEmailStrategy
    {
        string Subject { get; }
        string BuildBody(string captchaSTR, string effectiveTime);

        // 订单创建通知（管理员），由 CallTheManagerOrderCreationEmailStrategy 实现
        string BuildBody(string outTradeNo, string productName, string price) =>
            throw new NotSupportedException("This strategy does not support 3-parameter BuildBody.");

        // 订单支付通知（管理员），由 CallManagerOrderIsPaidEmailStrategy 实现
        string BuildBody(string outTradeNo, string accountId, string productName, string price) =>
            throw new NotSupportedException("This strategy does not support 4-parameter BuildBody.");
    }
}
