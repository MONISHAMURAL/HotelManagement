using HotelManagement.Models.Entities;
using HotelManagement.Models.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models.Request
{
    public class BookingRequest
    {

        public int SignInId { get; set; }
        public int RoomId { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        //public decimal TotalPrice { get; set; }
        public status BookingStatus { get; set; }
        public string RoomType { get; set; }

    }
}
