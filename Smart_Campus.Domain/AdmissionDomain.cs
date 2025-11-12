using System.ComponentModel.DataAnnotations;

namespace Smart_Campus.Domain
{
    public class AdmissionUser
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        public string? UserId { get; set; }
        [MaxLength(50)]
        public string? ChairManId { get; set; }
        [Required]
        [MaxLength(50)]
        public string? FirstName { get; set; }
        [MaxLength(50)]
        public string? LastName { get; set; }
        [Required]
        public DateTime? CreatedOn { get; set; }
    }
}
