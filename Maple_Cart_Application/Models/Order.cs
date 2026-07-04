using System.ComponentModel.DataAnnotations;

namespace Maple_Cart_Application.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        public string? Status { get; set; }
    }
}