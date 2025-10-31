using System.ComponentModel.DataAnnotations;

namespace picecofart.DTO
{
    public class artpicecdto
    {
        [Required, MaxLength(150)]
        public string artpiecetitle { get; set; }
        [MaxLength(500)]
        public string? artpiecedescription { get; set; }
        [Required, Range(0.01, double.MaxValue)]
        public decimal artpieceprice { get; set; }
        [Required]
        public int customerId { get; set; }//forkey
    }
}
