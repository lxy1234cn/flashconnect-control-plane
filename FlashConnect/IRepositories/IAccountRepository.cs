using FlashConnect.Entities;

namespace FlashConnect.IRepositories
{
    public interface IAccountRepository : IRepositoryBase<Account>
    {
        Task<Account?> FindByUsernameAsync(string username);
        Task<Account?> FindByEmailAsync(string email);
    }
}
