using Microsoft.EntityFrameworkCore;
using FlashConnect.Entities;
using FlashConnect.IRepositories;

namespace FlashConnect.Repositories
{
    public class AccountRepository : RepositoryBase<Account>, IAccountRepository
    {
        public AccountRepository(Datacontext context) : base(context) { }

        public async Task<Account?> FindByUsernameAsync(string username)
        {
            return await _context.Set<Account>().FirstOrDefaultAsync(a => a.accountName == username && !a.isDelete);
        }

        public async Task<Account?> FindByEmailAsync(string email)
        {
            return await _context.Set<Account>().FirstOrDefaultAsync(a => a.email == email && !a.isDelete);
        }
    }
}
