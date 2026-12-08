using FlashConnect.Interfaces;
using FlashConnect.Configers;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Net;
namespace FlashConnect.Services
{
    public class MailSendService: IMailSendService
    {

        //使用策略模式处理不同类型的邮件,相关代码已转移到文件夹Services/EmailStrategys，2025-10-4

        private readonly IOptionsMonitor<MailSendServiceConfig> _mailSendServiceConfig;
        private readonly IOptionsMonitor<CaptchaConfig> _captchaConfig;//2025-12-02
        private readonly IEmailStrategyFactory _emailStrategyFactory;//这里我改了，原来是用的IEmailStrategyFactory，现在直接用工厂，2025-11-28
        public MailSendService(IOptionsMonitor<MailSendServiceConfig> mailSendServiceConfig, IEmailStrategyFactory emailStrategyFactory, IOptionsMonitor<CaptchaConfig> captchaConfig)
        {
            _mailSendServiceConfig = mailSendServiceConfig;
            _emailStrategyFactory = emailStrategyFactory;
            _captchaConfig = captchaConfig;
        }

        public async Task SendMailSendServiceAsync(string SendToMailAdd, string captchaSTR, string emailType)//向该邮箱（SendToMailAdd）发送验证码（captchaSTR）
        {
            //目前已有类型
            //"AccountRegister"、"PasswordForget"、"AccountLogin"
            //"CallTheManagerOrderCreation"、"CallManagerOrderIsPaid"
            var emailStrategy = _emailStrategyFactory.GetEmailStrategy(emailType);//2025-10-4，策略待实现。new 已经实现2025-10-26

            MailMessage mailMessage = new MailMessage
            {
                From = new MailAddress(_mailSendServiceConfig.CurrentValue.EmailLocalAddress, "ClipFlow", System.Text.Encoding.UTF8),
                To = { new MailAddress(SendToMailAdd) },
                Bcc = { new MailAddress(SendToMailAdd) },
                Subject = emailStrategy.Subject,
                SubjectEncoding = System.Text.Encoding.UTF8,
                IsBodyHtml = true,
                Body = $@"{emailStrategy.BuildBody(captchaSTR,_captchaConfig.CurrentValue.CaptchaExpirationTime)}",
                BodyEncoding = System.Text.Encoding.UTF8
            };

            SmtpClient smtpClient = new SmtpClient(_mailSendServiceConfig.CurrentValue.Host, _mailSendServiceConfig.CurrentValue.Port);
            smtpClient.EnableSsl = true;
            smtpClient.Credentials = new NetworkCredential(_mailSendServiceConfig.CurrentValue.EmailLocalAddress, _mailSendServiceConfig.CurrentValue.keyword);
            try
            {
                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"邮件发送失败: {ex.Message}");
                throw;
            }
        }

        //管理员订单创建邮件通知，使用策略模式通过工厂获取邮件策略 2026-5-28
        public async Task SendMailToManagerOrderCreationAsync(string outTradeNo, string productName, string price)
        { 
            string ManagerEmail = _mailSendServiceConfig.CurrentValue.ManagerEmail;
            var emailStrategy = _emailStrategyFactory.GetEmailStrategy("CallTheManagerOrderCreation");

            MailMessage mailMessage = new MailMessage
            {
                From = new MailAddress(_mailSendServiceConfig.CurrentValue.EmailLocalAddress, "ClipFlow", System.Text.Encoding.UTF8),
                To = { new MailAddress(ManagerEmail) },
                Bcc = { new MailAddress(ManagerEmail) },
                Subject = emailStrategy.Subject,
                SubjectEncoding = System.Text.Encoding.UTF8,
                IsBodyHtml = true,
                Body = $@"{emailStrategy.BuildBody(outTradeNo, productName, price)}",
                BodyEncoding = System.Text.Encoding.UTF8
            };

            SmtpClient smtpClient = new SmtpClient(_mailSendServiceConfig.CurrentValue.Host, _mailSendServiceConfig.CurrentValue.Port);
            smtpClient.EnableSsl = true;
            smtpClient.Credentials = new NetworkCredential(_mailSendServiceConfig.CurrentValue.EmailLocalAddress, _mailSendServiceConfig.CurrentValue.keyword);
            try
            {
                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"邮件发送失败: {ex.Message}");
                throw;
            }
        }

        //管理员订单支付完成邮件通知，使用策略模式通过工厂获取邮件策略 2026-5-28
        public async Task SendMailToManagerOrderIsPaidAsync(string outTradeNo, string accountId, string productName, string price)
        { 
            var ManagerEmail = _mailSendServiceConfig.CurrentValue.ManagerEmail;
            var emailStrategy = _emailStrategyFactory.GetEmailStrategy("CallManagerOrderIsPaid");

            MailMessage mailMessage = new MailMessage
            {
                From = new MailAddress(_mailSendServiceConfig.CurrentValue.EmailLocalAddress, "ClipFlow", System.Text.Encoding.UTF8),
                To = { new MailAddress(ManagerEmail) },
                Bcc = { new MailAddress(ManagerEmail) },
                Subject = emailStrategy.Subject,
                SubjectEncoding = System.Text.Encoding.UTF8,
                IsBodyHtml = true,
                Body = $@"{emailStrategy.BuildBody(outTradeNo, accountId, productName, price)}",
                BodyEncoding = System.Text.Encoding.UTF8
            };

            SmtpClient smtpClient = new SmtpClient(_mailSendServiceConfig.CurrentValue.Host, _mailSendServiceConfig.CurrentValue.Port);
            smtpClient.EnableSsl = true;
            smtpClient.Credentials = new NetworkCredential(_mailSendServiceConfig.CurrentValue.EmailLocalAddress, _mailSendServiceConfig.CurrentValue.keyword);
            try
            {
                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"邮件发送失败: {ex.Message}");
                throw;
            }
        }
    }
}
