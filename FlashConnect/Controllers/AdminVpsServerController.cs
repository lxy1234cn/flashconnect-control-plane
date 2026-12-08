using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FlashConnect.Entities;
using FlashConnect.Interfaces;
using FlashConnect.IRepositories;
using FlashConnect.Models;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/admin/vps-servers")]
    [Authorize(Roles = "admin")]
    public class AdminVpsServerController : ControllerBase
    {
        private readonly IVpsServerService _vpsServerService;
        private readonly IWireGuardSlotService _slotService;
        private readonly IPackageCategoryRepository _packageCategoryRepo;

        public AdminVpsServerController(
            IVpsServerService vpsServerService,
            IWireGuardSlotService slotService,
            IPackageCategoryRepository packageCategoryRepo)
        {
            _vpsServerService = vpsServerService;
            _slotService = slotService;
            _packageCategoryRepo = packageCategoryRepo;
        }

        [HttpGet]
        public async Task<ApiResponse<List<VpsServer>>> GetList([FromQuery] string? packageId)
        {
            var list = await _vpsServerService.GetListAsync(packageId);
            return ApiResponse<List<VpsServer>>.Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<ApiResponse<VpsServer>> GetDetail(string id)
        {
            var server = await _vpsServerService.GetDetailAsync(id);
            if (server == null)
                return ApiResponse<VpsServer>.Fail("VPS 服务器不存在", 404);
            return ApiResponse<VpsServer>.Ok(server);
        }

        [HttpPost]
        public async Task<ApiResponse<VpsServer>> Create([FromBody] VpsServerRequest request)
        {
            var server = MapToEntity(request);
            server.id = null;

            // 加载关联套餐
            if (request.PackageCategoryIds.Count > 0)
            {
                server.PackageCategories = await _packageCategoryRepo
                    .FindAsync(p => request.PackageCategoryIds.Contains(p.id!));
            }

            var created = await _vpsServerService.CreateAsync(server);
            if (created == null)
                return ApiResponse<VpsServer>.Fail("创建失败", 400);
            return ApiResponse<VpsServer>.Ok(created, "VPS 服务器创建成功");
        }

        [HttpPut("{id}")]
        public async Task<ApiResponse<VpsServer>> Update(string id, [FromBody] VpsServerRequest request)
        {
            var server = MapToEntity(request);
            server.id = id;

            // 加载关联套餐
            if (request.PackageCategoryIds.Count > 0)
            {
                server.PackageCategories = await _packageCategoryRepo
                    .FindAsync(p => request.PackageCategoryIds.Contains(p.id!));
            }

            var updated = await _vpsServerService.UpdateAsync(id, server);
            if (updated == null)
                return ApiResponse<VpsServer>.Fail("VPS 服务器不存在", 404);
            return ApiResponse<VpsServer>.Ok(updated, "VPS 服务器更新成功");
        }

        [HttpDelete("{id}")]
        public async Task<ApiResponse<string>> Delete(string id)
        {
            var err = await _vpsServerService.DeleteAsync(id);
            if (err != null)
                return ApiResponse<string>.Fail(err, 404);
            return ApiResponse<string>.Ok("VPS 服务器已删除");
        }

        /// <summary>初始化 VPS 的 253 个槽位 — 生成密钥对并返回 wg0.conf</summary>
        [HttpPost("{id}/init-slots")]
        public async Task<ApiResponse<string>> InitSlots(string id)
        {
            try
            {
                var wgConfig = await _slotService.InitializeVpsSlotsAsync(id);
                return ApiResponse<string>.Ok(wgConfig, "槽位初始化成功，请将返回的配置复制到 VPS 的 /etc/wireguard/wg0.conf");
            }
            catch (InvalidOperationException ex)
            {
                return ApiResponse<string>.Fail(ex.Message, 400);
            }
        }

        private static VpsServer MapToEntity(VpsServerRequest request)
        {
            return new VpsServer
            {
                ServerName = request.ServerName,
                Country = request.Country,
                Host = request.Host,
                SshPort = request.SshPort,
                SshUser = request.SshUser,
                SshPassword = request.SshPassword,
                WireGuardInterface = request.WireGuardInterface,
                ServerPublicKey = request.ServerPublicKey,
                ServerPrivateKey = request.ServerPrivateKey,
                Endpoint = request.Endpoint,
                Port = request.Port,
                Subnet = request.Subnet,
                DNS = request.DNS,
                AllowedIPs = request.AllowedIPs,
                IsOnline = request.IsOnline
            };
        }
    }
}
