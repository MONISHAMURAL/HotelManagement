using HotelManagement.Models.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public decimal TotalPrice { get; set; }
        public status BookingStatus { get; set; }
        [ForeignKey("SignInId")]
        public int SignInId { get; set; }
        public SignIn signIn {  get; set; }
        //[ForeignKey("HotelId")]
        //public Hotel hotel { get; set; }
        [ForeignKey("RoomId")]
        public HotelAndRooms HotelAndRooms { get; set; }
        public string RoomType { get; set; }



    }
}
