namespace FlashConnect.Interfaces
{
    public interface ICaptchaService
    {
        Task<ApiResponse> SendResetPasswordCodeAsync(string email);
        Task<ApiResponse<bool>> VerifyResetPasswordCodeAsync(string email, string code);
    }
}
