using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionWebsite.Models
{
    public class Gallery
    {
        [Key]
        public int ImageID { get; set; }

        [Required]
        public int ServiceID { get; set; }

        [ForeignKey("ServiceID")]
        public virtual Service? Service { get; set; }

        [StringLength(255)]
        public string? BeforeImageURL { get; set; }

        [StringLength(255)]
        public string? AfterImageURL { get; set; }

        public string? Description { get; set; }
    }
}
