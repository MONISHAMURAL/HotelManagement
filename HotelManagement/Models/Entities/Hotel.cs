using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Models.Entities
{
    public class Hotel
    {
        public int Id { get; set; }
           public string HotelName { get; set; }
        public string Location { get; set; }
       public string ContactNumber { get; set; }
        [Required,EmailAddress]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@(gmail\.com|yahoo\.com)$",
         ErrorMessage = "Email contains yahoo or gmail")]
        public string Email { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public ICollection<HotelAndRooms> HotelsAndRooms { get; set; } = new List<HotelAndRooms>();


    }
}
