using FlashConnect.Entities;
using FlashConnect.IRepositories;

namespace FlashConnect.Repositories
{
    public class AccountTopUpRepository : RepositoryBase<AccountTopUp>, IAccountTopUpRepository
    {
        public AccountTopUpRepository(Datacontext context) : base(context) { }
    }
}
