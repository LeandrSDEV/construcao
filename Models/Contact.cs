using System.ComponentModel.DataAnnotations;

namespace ConstructionWebsite.Models
{
    public class Contact
    {
        [Key]
        public int ContactID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Phone { get; set; }

        public string? Message { get; set; }

        public DateTime ContactDate { get; set; } = DateTime.Now;
    }
}
