
using System.ComponentModel.DataAnnotations;

namespace Smart_Campus.Models.Admin
{
    public class ChairManDTO
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        [Required]
        public string? Password { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? PhoneNumber { get; set; }
        [Required]
        public string? CollegeName { get; set; }
    }
}
