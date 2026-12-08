using Microsoft.Extensions.Options;
using FlashConnect.Configers;
using FlashConnect.Entities;
using FlashConnect.Interfaces;
using FlashConnect.IRepositories;

namespace FlashConnect.Services
{
    public class CaptchaService : ICaptchaService
    {
        private readonly IAccountRepository _accountRepo;
        private readonly IAccountMappingCaptchaRepository _captchaRepo;
        private readonly IMailSendService _mailSendService;
        private readonly IOptionsMonitor<CaptchaConfig> _captchaConfig;
        private readonly IIdGenService _idGenService;
        private readonly IPasswordService _passwordService;

        public CaptchaService(
            IAccountRepository accountRepo,
            IAccountMappingCaptchaRepository captchaRepo,
            IMailSendService mailSendService,
            IOptionsMonitor<CaptchaConfig> captchaConfig,
            IIdGenService idGenService,
            IPasswordService passwordService)
        {
            _accountRepo = accountRepo;
            _captchaRepo = captchaRepo;
            _mailSendService = mailSendService;
            _captchaConfig = captchaConfig;
            _idGenService = idGenService;
            _passwordService = passwordService;
        }

        public async Task<ApiResponse> SendResetPasswordCodeAsync(string email)
        {
            var account = await _accountRepo.FindByEmailAsync(email);
            if (account == null)
                return ApiResponse.Fail("该邮箱未绑定账号");

            var code = new Random().Next(100000, 999999).ToString();

            var mapping = await _captchaRepo.FirstOrDefaultAsync(c => c.AccountId == account.id);
            if (mapping == null)
            {
                mapping = new AccountMappingCaptcha
                {
                    id = await _idGenService.NewTimeId_17lenth(),
                    AccountId = account.id,
                    isDelete = false
                };
                await _captchaRepo.AddAsync(mapping);
            }

            mapping.ResetPasswordCaptcha = code;
            mapping.CaptchaExpirationTime = DateTime.UtcNow.AddMinutes(
                int.Parse(_captchaConfig.CurrentValue.CaptchaExpirationTime));

            await _captchaRepo.UpdateByIdAsync(mapping.id!, mapping);
            await _captchaRepo.SaveChangesAsync();

            await _mailSendService.SendMailSendServiceAsync(email, code, "PasswordForget");

            return ApiResponse.Ok("验证码已发送");
        }

        public async Task<ApiResponse<bool>> VerifyResetPasswordCodeAsync(string email, string code)
        {
            var account = await _accountRepo.FindByEmailAsync(email);
            if (account == null)
                return new ApiResponse<bool> { Code = 400, Msg = "该邮箱未绑定账号" };

            var mapping = await _captchaRepo.FirstOrDefaultAsync(c => c.AccountId == account.id);
            if (mapping == null || mapping.ResetPasswordCaptcha != code)
                return new ApiResponse<bool> { Code = 400, Msg = "验证码错误" };

            if (mapping.CaptchaExpirationTime < DateTime.UtcNow)
                return new ApiResponse<bool> { Code = 400, Msg = "验证码已过期" };

            // 验证码校验成功后清除，防止重复使用
            mapping.ResetPasswordCaptcha = null;
            mapping.CaptchaExpirationTime = null;
            await _captchaRepo.UpdateByIdAsync(mapping.id!, mapping);
            await _captchaRepo.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true);
        }
    }
}
