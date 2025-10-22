using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Models.Request
{
    public class LoginRequest
    {
        //[DataType(DataType.EmailAddress)]
        //[RegularExpression(@"^[a-zA-Z0-9._%+-]+@(gmail\.com|yahoo\.com)$",
        //  ErrorMessage = "Email contains yahoo or gmail")]
        public string? Email { get; set; } 
        [Required, Range(1000000000, 9999999999)]
        public string? Phone { get; set; }
        public string Password { get; set; }
    }
}
