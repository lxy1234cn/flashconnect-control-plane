using FlashConnect.Entities;
using FlashConnect.Interfaces;
using FlashConnect.IRepositories;

namespace FlashConnect.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepo;
        private readonly IPasswordService _passwordService;
        private readonly IJwtService _jwtService;
        private readonly IIdGenService _idGenService;

        public AccountService(
            IAccountRepository accountRepo,
            IPasswordService passwordService,
            IJwtService jwtService,
            IIdGenService idGenService)
        {
            _accountRepo = accountRepo;
            _passwordService = passwordService;
            _jwtService = jwtService;
            _idGenService = idGenService;
        }

        // ===== 用户端 =====

        public async Task<string?> RegisterAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            if (password.Length < 6)
                return null;

            var exist = await _accountRepo.FindByUsernameAsync(username);
            if (exist != null)
                return null;

            var id = await _idGenService.NewTimeId_17lenth();
            var passwordHash = await _passwordService.HashPasswordAsync(password);

            var account = new Account
            {
                id = id,
                accountName = username,
                passwordHash = passwordHash,
                role = "user",
                Status = "active",
                RegisterTime = DateTime.UtcNow,
                isDelete = false
            };

            await _accountRepo.AddAsync(account);
            await _accountRepo.SaveChangesAsync();

            return await _jwtService.GenerateTokenAsync(id, username, "user");
        }

        public async Task<string?> LoginAsync(string username, string password)
        {
            var account = await _accountRepo.FindByUsernameAsync(username);
            if (account == null || account.isDelete)
                return null;

            if (account.Status == "banned")
                return null;

            var valid = await _passwordService.VerifyHashedPasswordAsync(password, account.passwordHash!);
            if (!valid)
                return null;

            return await _jwtService.GenerateTokenAsync(
                account.id!, account.accountName!, account.role!);
        }

        public async Task<Account?> GetProfileAsync(string userId)
            => await _accountRepo.GetByIdAsync(userId);

        public async Task<bool> BindEmailAsync(string userId, string email, string code)
        {
            var user = await _accountRepo.GetByIdAsync(userId);
            if (user == null) return false;

            user.email = email;
            await _accountRepo.UpdateByIdAsync(userId, user);
            await _accountRepo.SaveChangesAsync();
            return true;
        }

        // ===== 管理员：用户管理 =====

        public async Task<List<Account>> GetAllUsersAsync()
            => await _accountRepo.GetAllAsync();

        public async Task<Account?> GetUserDetailAsync(string id)
            => await _accountRepo.GetByIdAsync(id);

        public async Task<string?> BanUserAsync(string id)
        {
            var user = await _accountRepo.GetByIdAsync(id);
            if (user == null) return "用户不存在";
            if (user.role == "admin") return "不能封禁管理员账号";

            user.Status = "banned";
            await _accountRepo.UpdateByIdAsync(id, user);
            await _accountRepo.SaveChangesAsync();
            return null;
        }

        public async Task<string?> UnbanUserAsync(string id)
        {
            var user = await _accountRepo.GetByIdAsync(id);
            if (user == null) return "用户不存在";

            user.Status = "active";
            await _accountRepo.UpdateByIdAsync(id, user);
            await _accountRepo.SaveChangesAsync();
            return null;
        }

        public async Task<bool> ResetPasswordAsync(string email, string newPassword)
        {
            var user = await _accountRepo.FindByEmailAsync(email);
            if (user == null) return false;

            user.passwordHash = await _passwordService.HashPasswordAsync(newPassword);
            await _accountRepo.UpdateByIdAsync(user.id!, user);
            await _accountRepo.SaveChangesAsync();
            return true;
        }
    }
}
