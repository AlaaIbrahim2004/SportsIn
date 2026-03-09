namespace SportsInBLL.DTOs.Payments
{
    public class PaymentResponseDto
    {
        public string TransactionId { get; set; } = null!;
        public string? PaymentUrl { get; set; } // WebView if credit card
        public string? ReferenceCode { get; set; } // If Fawry like 987654321
        public string Status { get; set; } = "Pending";
    }
}
