namespace Lamasat.Application.DTOs.Order
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public string Method { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
    }
}