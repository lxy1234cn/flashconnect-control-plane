using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FlashConnect.Entities;
using FlashConnect.Interfaces;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "admin")]
    public class AdminUserController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ITopUpService _topUpService;

        public AdminUserController(IAccountService accountService, ITopUpService topUpService)
        {
            _accountService = accountService;
            _topUpService = topUpService;
        }

        [HttpGet("subscriptions")]
        public async Task<ApiResponse<List<AccountTopUp>>> GetSubscriptions()
        {
            var list = await _topUpService.GetAllTopUpsAsync();
            return ApiResponse<List<AccountTopUp>>.Ok(list);
        }

        [HttpGet]
        public async Task<ApiResponse<List<Account>>> GetList()
        {
            var users = await _accountService.GetAllUsersAsync();
            return ApiResponse<List<Account>>.Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ApiResponse<Account>> GetDetail(string id)
        {
            var user = await _accountService.GetUserDetailAsync(id);
            if (user == null)
                return ApiResponse<Account>.Fail("用户不存在", 404);
            return ApiResponse<Account>.Ok(user);
        }

        [HttpPost("{id}/ban")]
        public async Task<ApiResponse<string>> Ban(string id)
        {
            var err = await _accountService.BanUserAsync(id);
            if (err != null)
                return ApiResponse<string>.Fail(err, 400);
            return ApiResponse<string>.Ok("已封禁");
        }

        [HttpPost("{id}/unban")]
        public async Task<ApiResponse<string>> Unban(string id)
        {
            var err = await _accountService.UnbanUserAsync(id);
            if (err != null)
                return ApiResponse<string>.Fail(err, 400);
            return ApiResponse<string>.Ok("已解封");
        }
    }
}
