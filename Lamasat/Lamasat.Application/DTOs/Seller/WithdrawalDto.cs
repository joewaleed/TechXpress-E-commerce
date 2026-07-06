using System.ComponentModel.DataAnnotations;

namespace Lamasat.Application.DTOs.Seller
{
    public class WithdrawalDto
    {
        public int WithdrawalId { get; set; }
        public int SellerId { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }

    public class CreateWithdrawalDto
    {
        [Required]
        public int SellerId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(50)]
        public string Method { get; set; } = string.Empty;
    }
}