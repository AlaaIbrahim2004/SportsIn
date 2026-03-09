using SportsInDAL.Data.Entities.Enums.Payments;

namespace SportsInDAL.Data.Entities.Payments
{
    public class Transaction : BaseEntity
    {
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public TransactionStatus Status { get; set; }
        public TransactionTarget TargetType { get; set; }

        // Like Course ID ..
        public string TargetId { get; set; } = null!;


        public string? GatewayTransactionId { get; set; }
        public string? GatewayReferenceCode { get; set; } // Fawry
    }
}
