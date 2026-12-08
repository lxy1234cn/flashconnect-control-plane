namespace FlashConnect.Interfaces
{
    public interface IIdGenService
    {
        Task<string> NewGuid();
        Task<string> NewGuid(int length);
        Task<string> NewTimeId_17lenth();
    }
}
