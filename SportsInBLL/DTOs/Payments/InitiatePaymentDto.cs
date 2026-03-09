using SportsInDAL.Data.Entities.Enums.Payments;

namespace SportsInBLL.DTOs.Payments
{
    public class InitiatePaymentDto
    {
        public Guid TargetId { get; set; } // Course ID
        public TransactionTarget TargetType { get; set; } // Course, Subscription, etc.
        public PaymentMethod Method { get; set; } // CreditCard, Fawry, Wallet
        public string? MobileNumber { get; set; } // MobileWallet 
    }
}
