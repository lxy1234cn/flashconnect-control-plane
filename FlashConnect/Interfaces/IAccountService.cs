using FlashConnect.Entities;

namespace FlashConnect.Interfaces
{
    public interface IAccountService
    {
        // ===== 用户端（本次暂不实现） =====
        Task<string?> RegisterAsync(string username, string password);
        Task<string?> LoginAsync(string username, string password);
        Task<Account?> GetProfileAsync(string userId);
        Task<bool> BindEmailAsync(string userId, string email, string code);

        // ===== 管理员：用户管理 =====
        Task<List<Account>> GetAllUsersAsync();
        Task<Account?> GetUserDetailAsync(string id);
        Task<string?> BanUserAsync(string id);     // null=成功, string=错误信息
        Task<string?> UnbanUserAsync(string id);   // null=成功, string=错误信息

        // ===== 通用 =====
        Task<bool> ResetPasswordAsync(string email, string newPassword);
    }
}
