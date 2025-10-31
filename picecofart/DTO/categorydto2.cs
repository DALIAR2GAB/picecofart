using picecofart.Models;
using System.ComponentModel.DataAnnotations;

namespace picecofart.DTO
{
    public class categorydto2
    {
        [Required, MaxLength(100)]
        public string CategoryName { get; set; }

        public List<artpicecdto> artpieces { get; set; }

    }
}
