using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineShop.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Order Number")]
        public string OrderNumber { get; set; } = string.Empty;   // Real-world example: "ORD-20260406-001"

        [Required]
        [StringLength(150)]
        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; } 

        [Phone]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string PhoneNo { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [Required]
        [StringLength(500)]
        [Display(Name = "Shipping Address")]
        public string Address { get; set; } 

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; } //= DateTime.UtcNow;
        public virtual List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        //[StringLength(30)]
        //[Display(Name = "Order Status")]
        //public string Status { get; set; } = "Pending";   // Common real-world values: Pending, Confirmed, Shipped, Delivered, Cancelled, Returned

        //[Column(TypeName = "decimal(18,2)")]
        //[Display(Name = "Total Amount")]
        //public decimal TotalAmount { get; set; }

        //[StringLength(50)]
        //[Display(Name = "Payment Method")]
        //public string PaymentMethod { get; set; }   // Cash on Delivery, Credit Card, Mobile Banking, etc.


    }
}
