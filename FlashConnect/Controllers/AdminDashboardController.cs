using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FlashConnect.Interfaces;
using FlashConnect.Models;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/admin/dashboard")]
    [Authorize(Roles = "admin")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public AdminDashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<ApiResponse<DashboardResponse>> Get()
        {
            var data = await _dashboardService.GetAsync();
            return ApiResponse<DashboardResponse>.Ok(data);
        }
    }
}
