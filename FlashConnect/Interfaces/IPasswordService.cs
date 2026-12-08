namespace FlashConnect.Interfaces
{
    public interface IPasswordService
    {
        Task<string> HashPasswordAsync(string password);
        Task<bool> VerifyHashedPasswordAsync(string providedPassword, string hashedPassword);
    }
}
