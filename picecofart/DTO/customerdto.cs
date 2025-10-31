using System.ComponentModel.DataAnnotations;

namespace picecofart.DTO
{
    public class customerdto
    {
        
        [Required, MaxLength(100)]
        public string customername { get; set; }
        [Required, EmailAddress, MaxLength(100)]
        public string customeremail { get; set; }

    }
}
