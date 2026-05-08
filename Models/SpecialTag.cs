using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Models
{
    public class SpecialTag
    {
        public int Id { get; set; }
        [Required]
        [StringLength(20)]
        [Display(Name ="Spcial Tag")]
        public string Name { get; set; }
    }
}
