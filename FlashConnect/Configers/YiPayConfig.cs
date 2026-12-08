namespace FlashConnect.Configers
{

    //先搁置，后续再完善，后面再考虑支付接口的设计和实现
    public class YiPayConfig
    {
        public string Pid { get; set; } //= "商户ID";
        public string Key { get; set; } //= "商户密钥";

        public string SubmitUrl { get; set; } //= "https://www.ezfpy.cn/submit.php";

        public string NotifyUrl { get; set; } //= "https://域名/api/pay/notify";

        public string ReturnUrl { get; set; } //= "https://域名/pay/success";
        public string PublisherKey { get; set; }
        public string PrivateKey { get; set; }
    }
}
