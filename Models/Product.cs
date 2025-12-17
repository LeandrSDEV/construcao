using System.ComponentModel.DataAnnotations;

namespace ConstructionWebsite.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [StringLength(255)]
        public string? ImageURL { get; set; }
    }
}
