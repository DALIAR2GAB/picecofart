using System.ComponentModel.DataAnnotations;

namespace picecofart.DTO
{
    public class categorydto
    {
        [Required, MaxLength(100)]
        public string CategoryName { get; set; }

    }
}
