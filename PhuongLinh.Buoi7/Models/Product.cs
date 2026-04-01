using System.ComponentModel.DataAnnotations;

namespace PhuongLinh.Buoi7.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }
        //Foreign key
        public int CategoryId { get; set; }
        //Navigation property
        public Category? Category { get; set; }

    }

}
