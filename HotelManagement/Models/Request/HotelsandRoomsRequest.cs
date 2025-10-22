using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models.Request
{
    public class HotelsandRoomsRequest
    {
        
        public int RoomNo { get; set; }
        public double Price { get; set; }

        public string RoomType { get; set; }
        public int Members { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int HotelId { get; set; }
    }
}
