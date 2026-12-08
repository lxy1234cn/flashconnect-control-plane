using FlashConnect.Entities;

namespace FlashConnect.IRepositories
{
    public interface IVpsServerRepository : IRepositoryBase<VpsServer>
    {
        Task<List<VpsServer>> GetByPackageIdAsync(string packageId);
        Task<VpsServer?> GetByIdWithPackagesAsync(string id);
    }
}
