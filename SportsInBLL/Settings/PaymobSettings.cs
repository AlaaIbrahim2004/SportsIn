namespace SportsInBLL.Settings
{
    public class PaymobSettings
    {
        public string ApiKey { get; set; } = null!;
        public string FawryIntegrationId { get; set; } = null!;
        public string WalletIntegrationId { get; set; } = null!;
        public string CardIntegrationId { get; set; } = null!;
        public string IframeId { get; set; } = null!;
        public string HMACSecret { get; set; } = null!; //  Secure Webhook
    }
}