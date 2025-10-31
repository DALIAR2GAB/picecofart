using System.ComponentModel.DataAnnotations;

namespace picecofart.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required,MaxLength(100)]
        public string CategoryName { get; set; }

        public List<artpiece> artpieces { get; set; } 
    }
}

/*
Id: Integer (Primary Key)
Name: String (Required, max 100)*/
