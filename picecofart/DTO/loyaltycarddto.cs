using System.ComponentModel.DataAnnotations;

namespace picecofart.DTO
{
    public class loyaltycarddto
    {
        [Required, MaxLength(16)]
        public string LoyaltyCardcardNumber { get; set; }

        [Required, Range(0, double.MaxValue)]
        public decimal LoyaltyCardbalance { get; set; }

        [Required]
        public int customerId { get; set; } // Foreign Key
    }
}
