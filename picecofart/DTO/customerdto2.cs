using picecofart.Models;
using System.ComponentModel.DataAnnotations;

namespace picecofart.DTO
{
    public class customerdto2
    {
        [Required, MaxLength(100)]
        public string customername { get; set; }
        [Required, EmailAddress, MaxLength(100)]
        public string customeremail { get; set; }

        public List<artpicecdto> artpieces { get; set; }
        public List<loyaltycarddto> loyaltyCards { get; set; }
    }
}
