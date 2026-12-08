using FlashConnect.Entities;

namespace FlashConnect.Interfaces
{
    public interface IPackageService
    {
        // ===== 用户端 & 管理员通用 =====
        Task<List<PackageCategory>> GetListAsync();
        Task<PackageCategory?> GetDetailAsync(string packageId);

        // ===== 管理员：套餐管理 =====
        Task<PackageCategory?> CreatePackageAsync(PackageCategory package);
        Task<PackageCategory?> UpdatePackageAsync(string id, PackageCategory package);
        Task<string?> DeletePackageAsync(string id);
    }
}
