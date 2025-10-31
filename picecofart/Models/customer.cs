using System.ComponentModel.DataAnnotations;

namespace picecofart.Models
{
    public class customer
    {
        [Key]
        public int customerId { get; set; }
        [Required,MaxLength(100)]
        public string customername { get; set; }
        [Required,EmailAddress,MaxLength(100)]   
        public string customeremail { get; set; }

        public List<artpiece> artpieces { get; set; }
        public List<LoyaltyCard> loyaltyCards { get; set; }
    }
}

/*Id: Integer (Primary Key)
Name: String (Required, max 100)
Email: String (Required, valid email, max 100)*/
