using Microsoft.AspNetCore.Mvc;
using FlashConnect.Entities;
using FlashConnect.Interfaces;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/packages")]
    public class PackageController : ControllerBase
    {
        private readonly IPackageService _packageService;

        public PackageController(IPackageService packageService)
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
    }
}
