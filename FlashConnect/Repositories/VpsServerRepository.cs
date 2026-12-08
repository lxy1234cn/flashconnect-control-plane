using Microsoft.EntityFrameworkCore;
using FlashConnect.Entities;
using FlashConnect.IRepositories;

namespace FlashConnect.Repositories
{
    public class VpsServerRepository : RepositoryBase<VpsServer>, IVpsServerRepository
    {
        public VpsServerRepository(Datacontext context) : base(context) { }

        public async Task<List<VpsServer>> GetByPackageIdAsync(string packageId)
        {
            return await _context.VpsServerTable
                .Where(e => !e.isDelete && e.PackageCategories.Any(p => p.id == packageId))
                .ToListAsync();
        }

        public async Task<VpsServer?> GetByIdWithPackagesAsync(string id)
        {
            return await _context.VpsServerTable
                .Include(s => s.PackageCategories)
                .FirstOrDefaultAsync(s => s.id == id && !s.isDelete);
        }
    }
}
