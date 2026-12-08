namespace FlashConnect.Entities
{
    public class AccountMappingCaptcha:BaseEntity
    {
        //主键id使用baseentity的id
        public string? AccountId { get; set; }//账号id
        public string? ResetPasswordCaptcha { get; set; }//存储修改密码验证码，2025-12-02，验证码有效期10分钟，后端定时任务清理过期验证码
        public string? ChangeAccountNameCaptcha { get; set; }//存储修改用户名验证码，2025-12-02，验证码有效期10分钟，后端定时任务清理过期验证码
        public DateTime? CaptchaExpirationTime { get; set; }//存储验证码过期时间的Ticks字符串，2025-12-02
    }
}
