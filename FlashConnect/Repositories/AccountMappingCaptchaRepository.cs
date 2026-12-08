using FlashConnect.Entities;
using FlashConnect.IRepositories;

namespace FlashConnect.Repositories
{
    public class AccountMappingCaptchaRepository : RepositoryBase<AccountMappingCaptcha>, IAccountMappingCaptchaRepository
    {
        public AccountMappingCaptchaRepository(Datacontext context) : base(context) { }
    }
}
