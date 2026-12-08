namespace FlashConnect.Interfaces
{
    public interface IEmailStrategyFactory
    {
        IEmailStrategy GetEmailStrategy(string emailType);
    }
}
