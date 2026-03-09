namespace SportsInBLL.Services
{
    using System.Net.Http.Json;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.Json.Serialization;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json.Linq;
    using SportsInBLL.Settings;

    public class PaymobIntegrationService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://accept.paymob.com/api/";
        private readonly PaymobSettings _settings;

        public PaymobIntegrationService(HttpClient httpClient, IOptions<PaymobSettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;
        }

        // Auth Token
        public async Task<string?> GetAuthTokenAsync()
        {
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}auth/tokens", new { api_key = _settings.ApiKey });
            //var data = await response.Content.ReadFromJsonAsync<JsonElement>();

            //return data.GetProperty("token").GetString();
            var data = await response.Content.ReadFromJsonAsync<PaymobAuthResponse>();
            return data?.Token;
        }


        // Record
        public async Task<long?> CreateOrderAsync(string token, decimal amount)
        {
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}ecommerce/orders", new
            {
                auth_token = token,
                amount_cents = (int)(amount * 100),
                currency = "EGP"
            });

            if (!response.IsSuccessStatusCode) return null;

            var data = await response.Content.ReadFromJsonAsync<PaymobOrderResponse>();
            return data?.Id;
        }


        // Get Payment Key 
        public async Task<string?> GetPaymentKeyAsync(string token, long orderId, decimal amount, string integrationId, string email, string firstName, string lastName)
        {
            if (string.IsNullOrEmpty(integrationId)) return null;

            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}acceptance/payment_keys", new
            {
                auth_token = token,
                amount_cents = (int)(amount * 100),
                expiration = 3600,
                order_id = orderId,
                billing_data = new
                {
                    first_name = firstName,
                    last_name = lastName,
                    email = email,
                    phone_number = "01062681138",
                    city = "Fayoum", // Try
                    country = "EG",
                    street = "NA",
                    building = "NA",
                    floor = "NA",
                    apartment = "NA"
                },
                currency = "EGP",
                integration_id = int.Parse(integrationId)
            });

            if (!response.IsSuccessStatusCode) return null;

            var data = await response.Content.ReadFromJsonAsync<PaymobPaymentKeyResponse>();
            return data?.Token;
        }


        // Get Fawry Code
        public async Task<string?> GetFawryCodeAsync(string paymentKey)
        {
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}acceptance/payments/pay", new
            {
                source = new
                {
                    identifier = "AGGREGATOR",
                    subtype = "AGGREGATOR"
                },
                payment_token = paymentKey
            });

            if (!response.IsSuccessStatusCode) return null;

            var data = await response.Content.ReadFromJsonAsync<PaymobFawryResponse>();
            return data?.Data?.Bill_Reference.ToString();
        }



        public async Task<string?> GetWalletPaymentUrlAsync(string paymentKey, string mobileNumber)
        {
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}acceptance/payments/pay", new
            {
                source = new
                {
                    identifier = mobileNumber,
                    subtype = "WALLET"
                },
                payment_token = paymentKey
            });

            if (!response.IsSuccessStatusCode) return null;

            var jsonString = await response.Content.ReadAsStringAsync();

            System.Diagnostics.Debug.WriteLine($"Paymob Wallet Raw Response: {jsonString}");

            var data = await response.Content.ReadFromJsonAsync<PaymobWalletResponse>();
            return data?.RedirectUrl ?? data?.IframeRedirectionUrl ?? data?.Url;
        }


        public bool VerifyPaymobHmac(string hmacFromQuery, JObject payload)
        {
            var obj = payload["obj"];
            if (obj == null) return false;

            string createdAt = obj["created_at"]?.ToString(Newtonsoft.Json.Formatting.None).Trim('"') ?? "";


            string concatenatedString =
                obj["amount_cents"]?.ToString() +
                createdAt +
                obj["currency"]?.ToString() +
                obj["error_occured"]?.ToString().ToLower() +
                obj["has_parent_transaction"]?.ToString().ToLower() +
                obj["id"]?.ToString() +
                obj["integration_id"]?.ToString() +
                obj["is_3d_secure"]?.ToString().ToLower() +
                obj["is_auth"]?.ToString().ToLower() +
                obj["is_capture"]?.ToString().ToLower() +
                obj["is_refunded"]?.ToString().ToLower() +
                obj["is_standalone_payment"]?.ToString().ToLower() +
                obj["is_voided"]?.ToString().ToLower() +
                obj["order"]?["id"]?.ToString() +
                obj["owner"]?.ToString() +
                obj["pending"]?.ToString().ToLower() +
                obj["source_data"]?["pan"]?.ToString() +
                obj["source_data"]?["sub_type"]?.ToString() +
                obj["source_data"]?["type"]?.ToString() +
                obj["success"]?.ToString().ToLower();

            System.Diagnostics.Debug.WriteLine($"Concatenated String: {concatenatedString}");

            string cleanHmac = hmacFromQuery.ToLower().Replace("hmac", "");

            byte[] keyByte = Encoding.UTF8.GetBytes(_settings.HMACSecret);
            byte[] messageBytes = Encoding.UTF8.GetBytes(concatenatedString);

            using (var hmacsha512 = new HMACSHA512(keyByte))
            {
                byte[] hashmessage = hmacsha512.ComputeHash(messageBytes);
                string calculatedHmac = BitConverter.ToString(hashmessage).Replace("-", "").ToLower();

                System.Diagnostics.Debug.WriteLine($"Calculated: {calculatedHmac}");
                System.Diagnostics.Debug.WriteLine($"Incoming  : {cleanHmac}");

                return calculatedHmac.Equals(cleanHmac, StringComparison.OrdinalIgnoreCase);
                //return calculatedHmac == hmacFromQuery.ToLower();
            }
        }





        private class PaymobAuthResponse { [JsonPropertyName("token")] public string Token { get; set; } = null!; }
        private class PaymobOrderResponse { [JsonPropertyName("id")] public long? Id { get; set; } }
        private class PaymobPaymentKeyResponse { [JsonPropertyName("token")] public string Token { get; set; } = null!; }

        private class PaymobFawryResponse { [JsonPropertyName("data")] public PaymobFawryData Data { get; set; } = null!; }
        private class PaymobFawryData { [JsonPropertyName("bill_reference")] public long Bill_Reference { get; set; } }

        private class PaymobWalletResponse
        {
            [JsonPropertyName("redirect_url")]
            public string? RedirectUrl { get; set; }

            [JsonPropertyName("iframe_redirection_url")]
            public string? IframeRedirectionUrl { get; set; }

            [JsonPropertyName("url")]
            public string? Url { get; set; }
        }
    }


}
