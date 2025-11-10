
using System.ComponentModel.DataAnnotations;

namespace Smart_Campus.Models.Admin
{
    public class UpdateChairman
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CollegeName { get; set; }
    }
}
