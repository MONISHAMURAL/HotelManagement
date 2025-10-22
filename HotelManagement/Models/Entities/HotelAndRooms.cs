using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models.Entities
{
    public class HotelAndRooms
    {
        public int Id { get; set; }
        
        public int HotelId { get; set; }
        [ForeignKey("HotelId")]
        public Hotel Hotel { get; set; }

        public int RoomNo { get; set; }
        public double Price { get; set; }

        public string RoomType { get; set; }
        public int Members { get;set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
      
    }
}
