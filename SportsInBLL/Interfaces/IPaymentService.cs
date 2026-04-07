using Newtonsoft.Json.Linq;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Payments;

namespace SportsInBLL.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto?> InitiatePaymentAsync(InitiatePaymentDto dto, string userId);

        Task<AuthResponseDto> ProcessPaymentWebhookAsync(Guid transactionId, string gatewayStatus, string hmacHeader, JObject fullPayload);

        Task<IEnumerable<SubscriptionPlanResponseDto>> GetAvailablePlansAsync();

        Task<AuthResponseDto> ManuallyActivatePaymentAsync(string orderId);

        Task<UserCurrentSubscriptionDetailsDto?> GetUserCurrentSubscriptionAsync(string userId);
    }
}
