using System.ComponentModel.DataAnnotations;

namespace picecofart.Models
{
    public class LoyaltyCard
    {

        [Key]
        public int LoyaltyCardId { get; set; }

        [Required, MaxLength(16)]
        public string LoyaltyCardcardNumber { get; set; }

        [Required, Range(0, double.MaxValue)]
        public decimal LoyaltyCardbalance { get; set; }

        [Required]
        public int customerId { get; set; } // Foreign Key
         
        public customer? customer { get; set; } // Navigation property

    }
}
/*Id: Integer (Primary Key)
CardNumber: String (Required, unique, max 16)
Balance: Decimal (Required, non-negative)
CustomerId: Integer (Foreign Key, unique, Required)*/
