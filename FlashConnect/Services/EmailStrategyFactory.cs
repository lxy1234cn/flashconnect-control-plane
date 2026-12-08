using FlashConnect.Interfaces;
using FlashConnect.Services.EmailStrategys;
namespace FlashConnect.Services
{
    public class EmailStrategyFactory: IEmailStrategyFactory
    {
        private readonly Dictionary<string, IEmailStrategy> _emailStrategies;

        public EmailStrategyFactory()
        {
            _emailStrategies = new Dictionary<string, IEmailStrategy>
            {
                ["AccountRegister"] = new AccountRegisterEmailStrategy(),
                ["PasswordForget"] = new PasswordForgetEmailStrategy(),
                ["AccountLogin"] = new AccountLoginEmailStrategy(),
                ["CallTheManagerOrderCreation"] = new CallTheManagerOrderCreationEmailStrategy(),
                ["CallManagerOrderIsPaid"] = new CallManagerOrderIsPaidEmailStrategy()
            };
        }

        public IEmailStrategy GetEmailStrategy(string emailType)
        {
            if (_emailStrategies.TryGetValue(emailType, out var strategy))
                return strategy;

            throw new ArgumentException($"未注册的邮件策略类型：{emailType}", nameof(emailType));
        }
    }
}
