using Microsoft.AspNetCore.Mvc;
using FlashConnect.Interfaces;
using FlashConnect.Models;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ICaptchaService _captchaService;

        public AuthController(IAccountService accountService, ICaptchaService captchaService)
        {
            _accountService = accountService;
            _captchaService = captchaService;
        }

        [HttpPost("register")]
        public async Task<ApiResponse<string>> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return ApiResponse<string>.Fail("用户名和密码不能为空");

            if (request.Password.Length < 6)
                return ApiResponse<string>.Fail("密码长度不能少于6位");

            var token = await _accountService.RegisterAsync(request.Username, request.Password);
            if (token == null)
                return ApiResponse<string>.Fail("注册失败，用户名可能已存在");

            return ApiResponse<string>.Ok(token);
        }

        [HttpPost("login")]
        public async Task<ApiResponse<string>> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return ApiResponse<string>.Fail("用户名和密码不能为空");

            var token = await _accountService.LoginAsync(request.Username, request.Password);
            if (token == null)
                return ApiResponse<string>.Fail("用户名或密码错误", 401);

            return ApiResponse<string>.Ok(token);
        }

        [HttpPost("forgot-password")]
        public async Task<ApiResponse> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                return ApiResponse.Fail("邮箱不能为空");

            return await _captchaService.SendResetPasswordCodeAsync(request.Email);
        }

        [HttpPost("reset-password")]
        public async Task<ApiResponse> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.NewPassword))
                return ApiResponse.Fail("参数不完整");

            if (request.NewPassword.Length < 6)
                return ApiResponse.Fail("密码长度不能少于6位");

            var verify = await _captchaService.VerifyResetPasswordCodeAsync(request.Email, request.Code);
            if (verify.Code != 200)
                return verify;

            var ok = await _accountService.ResetPasswordAsync(request.Email, request.NewPassword);
            if (!ok)
                return ApiResponse.Fail("重置密码失败");

            return ApiResponse.Ok("密码已重置");
        }
    }
}
