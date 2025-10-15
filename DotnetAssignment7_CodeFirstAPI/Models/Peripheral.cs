using System.ComponentModel.DataAnnotations;

namespace DotnetAssignment7_CodeFirstAPI.Models
{
    public class Peripheral
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int QuantityInStock { get; set; }
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public double Price { get; set; }
        public DateTime AddedDate { get; set; }
    }
}
