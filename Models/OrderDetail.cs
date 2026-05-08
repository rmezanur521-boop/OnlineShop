using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineShop.Models
{
        public class OrderDetail
        {
            [Key]
            public int Id { get; set; }

            [Required]
            public int OrderId { get; set; } 

            [Required]
            public int ProductId { get; set; } 

            [ForeignKey("OrderId")]
            public virtual Order Order { get; set; }

            [ForeignKey("ProductId")]
            public virtual Product Product { get; set; }
        }

    
}
