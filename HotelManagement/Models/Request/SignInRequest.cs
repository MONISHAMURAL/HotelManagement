using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Models.Request
{
    public class SignInRequest
    {

        public string Username { get; set; }
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).+$", ErrorMessage = "Password contains upper,lower,number and special character")]
        public string Password { get; set; }
        [Required, DataType(DataType.EmailAddress)]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@(gmail\.com|yahoo\.com)$",
         ErrorMessage = "Email contains yahoo or gmail")]
        public string Email { get; set; }
        [Required, Range(1000000000, 9999999999)]
        public string Phone { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match.")]
        public string confirmPassword { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
        public string ModifiedBy { get; set; }


    }
}
