using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FlashConnect.Entities;
using FlashConnect.Interfaces;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/admin/packages")]
    [Authorize(Roles = "admin")]
    public class AdminPackageController : ControllerBase
    {
        private readonly IPackageService _packageService;

        public AdminPackageController(IPackageService packageService)
        {
            _packageService = packageService;
        }

        [HttpGet]
        public async Task<ApiResponse<List<PackageCategory>>> GetList()
        {
            var list = await _packageService.GetListAsync();
            return ApiResponse<List<PackageCategory>>.Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<ApiResponse<PackageCategory>> GetDetail(string id)
        {
            var pkg = await _packageService.GetDetailAsync(id);
            if (pkg == null)
                return ApiResponse<PackageCategory>.Fail("套餐不存在", 404);
            return ApiResponse<PackageCategory>.Ok(pkg);
        }

        [HttpPost]
        public async Task<ApiResponse<PackageCategory>> Create([FromBody] PackageCategory package)
        {
            package.id = null;
            var created = await _packageService.CreatePackageAsync(package);
            if (created == null)
                return ApiResponse<PackageCategory>.Fail("创建失败", 400);
            return ApiResponse<PackageCategory>.Ok(created, "套餐创建成功");
        }

        [HttpPut("{id}")]
        public async Task<ApiResponse<PackageCategory>> Update(string id, [FromBody] PackageCategory package)
        {
            var updated = await _packageService.UpdatePackageAsync(id, package);
            if (updated == null)
                return ApiResponse<PackageCategory>.Fail("套餐不存在", 404);
            return ApiResponse<PackageCategory>.Ok(updated, "套餐更新成功");
        }

        [HttpDelete("{id}")]
        public async Task<ApiResponse<string>> Delete(string id)
        {
            var err = await _packageService.DeletePackageAsync(id);
            if (err != null)
                return ApiResponse<string>.Fail(err, 404);
            return ApiResponse<string>.Ok("套餐已删除");
        }
    }
}
