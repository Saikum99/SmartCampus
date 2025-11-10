using System.ComponentModel.DataAnnotations;

namespace Smart_Campus.Domain
{
    public class ChairMan
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        public string? UserId { get; set; }
        [Required]
        [MaxLength(50)]
        public string? FirstName { get; set; }
        [MaxLength(50)]
        public string? LastName { get; set; }
        [Required]
        [MaxLength(30)]
        public string? Email { get; set; }
        [Required]
        [MaxLength(20)]
        public string? PhoneNumber { get; set; }
        [Required]
        [MaxLength(50)]
        public string? CollegeName { get; set; }
        [Required]
        public DateTime? CreatedOn { get; set; }
    }
}
