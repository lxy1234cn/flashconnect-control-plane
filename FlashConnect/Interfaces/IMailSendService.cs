namespace FlashConnect.Interfaces
{
    public interface IMailSendService
    {
        //emailType:AccountRegister,PasswordForget,FriendVerification该参数用于策略模式选择不同的邮件模板，2025-10-4
        Task SendMailSendServiceAsync(string SendToMailAdd, string captchaSTR, string emailType);
        //这两个方法，其他项目里面可以删除。因为这个是订单相关的邮件通知，其他项目可能没有订单，所以不需要这两个方法，2026-3-20
        Task SendMailToManagerOrderCreationAsync(string outTradeNo, string productName, string price);
        Task SendMailToManagerOrderIsPaidAsync(string outTradeNo, string accountId, string productName, string price);
    }
}
