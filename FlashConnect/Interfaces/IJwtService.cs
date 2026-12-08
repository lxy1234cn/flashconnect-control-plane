namespace FlashConnect.Interfaces
{
    public interface IJwtService
    {
        Task<string> GenerateTokenAsync(string userId, string username, string role);
    }
}
