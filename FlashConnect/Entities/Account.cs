namespace FlashConnect.Entities
{
    public class Account:BaseEntity
    {
        public string? accountName { get; set; }
        public string? passwordHash { get; set; }
        public string? role { get; set; } //角色：user/admin
        public string? email { get; set; }//可选，用于忘记密码，修改密码，和通知用户
        public string? Status { get; set; }//
        public DateTime? RegisterTime { get; set; }
    }
}
