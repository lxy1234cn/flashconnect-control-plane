namespace FlashConnect.Models
{
    public class SubscriptionResponse
    {
        public bool HasSubscription { get; set; }
        public string? PackageId { get; set; }
        public string? PackageName { get; set; }
        public DateTime? ExpireDate { get; set; }
        public bool Expired { get; set; }
        public int DaysRemaining { get; set; }
    }
}
