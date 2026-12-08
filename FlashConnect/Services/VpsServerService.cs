using FlashConnect.Entities;
using FlashConnect.Interfaces;
using FlashConnect.IRepositories;
using FlashConnect.Models;

namespace FlashConnect.Services
{
    public class VpsServerService : IVpsServerService
    {
        private readonly IVpsServerRepository _repo;
        private readonly IAccountTopUpRepository _topUpRepo;
        private readonly IIdGenService _idGenService;

        public VpsServerService(IVpsServerRepository repo, IAccountTopUpRepository topUpRepo, IIdGenService idGenService)
        {
            _repo = repo;
            _topUpRepo = topUpRepo;
            _idGenService = idGenService;
        }

        /// <summary>获取用户套餐下的可用 VPS 列表（不涉及槽位分配）</summary>
        public async Task<List<VpsNodeInfo>> GetAvailableForUserAsync(string userId)
        {
            var topUp = await _topUpRepo.GetByIdAsync(userId);
            if (topUp == null || string.IsNullOrEmpty(topUp.PackageId))
                return new();

            var servers = await _repo.GetByPackageIdAsync(topUp.PackageId);
            return servers
                .Where(s => s.IsOnline && !s.isDelete)
                .Select(s => new VpsNodeInfo
                {
                    Id = s.id ?? "",
                    NodeName = s.ServerName,
                    Country = s.Country,
                    Endpoint = s.Endpoint
                })
                .ToList();
        }

        public async Task<List<VpsServer>> GetListAsync(string? packageId = null)
        {
            if (!string.IsNullOrEmpty(packageId))
                return await _repo.GetByPackageIdAsync(packageId);
            return await _repo.GetAllAsync();
        }

        public async Task<VpsServer?> GetDetailAsync(string id)
            => await _repo.GetByIdWithPackagesAsync(id);

        public async Task<VpsServer?> CreateAsync(VpsServer server)
        {
            server.id = await _idGenService.NewTimeId_17lenth();
            server.isDelete = false;
            await _repo.AddAsync(server);
            await _repo.SaveChangesAsync();
            return server;
        }

        public async Task<VpsServer?> UpdateAsync(string id, VpsServer server)
        {
            // 用 Include 加载现有实体（含套餐导航），以便更新多对多关联
            var existing = await _repo.GetByIdWithPackagesAsync(id);
            if (existing == null) return null;

            server.id = id;
            server.isDelete = existing.isDelete;
            await _repo.UpdateByIdAsync(id, server);

            // 同步套餐关联（清除旧的，添加新的）
            existing.PackageCategories.Clear();
            foreach (var pkg in server.PackageCategories)
                existing.PackageCategories.Add(pkg);

            await _repo.SaveChangesAsync();
            return existing;
        }

        public async Task<string?> DeleteAsync(string id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return "VPS 服务器不存在";
            await _repo.DeleteByIdAsync(id);
            await _repo.SaveChangesAsync();
            return null;
        }
    }
}
