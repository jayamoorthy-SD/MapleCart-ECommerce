using System.ComponentModel.DataAnnotations;

namespace Maple_Cart_Application.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<Product>? Products { get; set; }
    }
}