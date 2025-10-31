using System.ComponentModel.DataAnnotations;

namespace picecofart.Models
{
    public class artpiece
    {   
        [Key]
        public int artpieceId { get; set; }
        [Required, MaxLength(150)]
        public string artpiecetitle { get; set; }
        [MaxLength(500)]
        public string? artpiecedescription { get; set; }
        [Required, Range(0.01, double.MaxValue)]
        public decimal artpieceprice { get; set; }
        [Required]
        public int customerId { get; set; }//forkey

        public customer? customer { get; set; } // Navigation property
        public List<Category> categories { get; set; }
    }
}

/*Id: Integer (Primary Key)
Title: String (Required, max 150)
Description: String (Optional, max 500)
Price: Decimal (Required, positive)
CustomerId: Integer (Foreign Key, Required)*/
