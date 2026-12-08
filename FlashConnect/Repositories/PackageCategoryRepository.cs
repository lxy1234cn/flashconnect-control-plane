using FlashConnect.Entities;
using FlashConnect.IRepositories;

namespace FlashConnect.Repositories
{
    public class PackageCategoryRepository : RepositoryBase<PackageCategory>, IPackageCategoryRepository
    {
        public PackageCategoryRepository(Datacontext context) : base(context) { }
    }
}
