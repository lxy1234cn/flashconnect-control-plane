using FlashConnect.Entities;
using FlashConnect.Interfaces;
using FlashConnect.IRepositories;

namespace FlashConnect.Services
{
    public class PackageService : IPackageService
    {
        private readonly IPackageCategoryRepository _packageRepo;
        private readonly IIdGenService _idGenService;

        public PackageService(
            IPackageCategoryRepository packageRepo,
            IIdGenService idGenService)
        {
            _packageRepo = packageRepo;
            _idGenService = idGenService;
        }

        public async Task<List<PackageCategory>> GetListAsync()
            => await _packageRepo.GetAllAsync();

        public async Task<PackageCategory?> GetDetailAsync(string packageId)
            => await _packageRepo.GetByIdAsync(packageId);

        // ===== 管理员：套餐管理 =====

        public async Task<PackageCategory?> CreatePackageAsync(PackageCategory package)
        {
            package.id = await _idGenService.NewTimeId_17lenth();
            package.isDelete = false;

            await _packageRepo.AddAsync(package);
            await _packageRepo.SaveChangesAsync();
            return package;
        }

        public async Task<PackageCategory?> UpdatePackageAsync(string id, PackageCategory package)
        {
            var existing = await _packageRepo.GetByIdAsync(id);
            if (existing == null)
                return null;

            package.id = id;
            package.isDelete = existing.isDelete;

            await _packageRepo.UpdateByIdAsync(id, package);
            await _packageRepo.SaveChangesAsync();
            return package;
        }

        public async Task<string?> DeletePackageAsync(string id)
        {
            var existing = await _packageRepo.GetByIdAsync(id);
            if (existing == null)
                return "套餐不存在";

            await _packageRepo.DeleteByIdAsync(id);
            await _packageRepo.SaveChangesAsync();
            return null;
        }
    }
}
