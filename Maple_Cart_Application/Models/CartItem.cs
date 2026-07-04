using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Maple_Cart_Application.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }

        public int CustomerId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
    }
}