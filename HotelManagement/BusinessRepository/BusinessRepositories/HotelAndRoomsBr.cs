using HotelManagement.BusinessRepository.IBusinessRepositories;
using HotelManagement.Data;
using HotelManagement.Models.Entities;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.BusinessRepository.BusinessRepositories
{
    public class HotelAndRoomsBr:IHotelsAndRoomsBr
    {
        private readonly AppDbContext _appDbContext;
        public HotelAndRoomsBr(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<HotelsandRoomsResponse> CreateRoomsAvailability(HotelsandRoomsRequest hotelsandRoomsRequest)
        {
            var res=new HotelsandRoomsResponse();
            try
            {
                if (hotelsandRoomsRequest.HotelId== null)
                {
                   return new HotelsandRoomsResponse()
                    {
                        Message = "Hotel Id is to be added"
                    };
                }
                if(_appDbContext.Hotels.Any(h=>h.Id==hotelsandRoomsRequest.HotelId)==false)
                {
                    return new HotelsandRoomsResponse()
                    {
                        Message = "Hotel Id is not present"
                    };
                }
                if(await _appDbContext.Rooms.AnyAsync(x => x.RoomNo == hotelsandRoomsRequest.RoomNo && x.HotelId==hotelsandRoomsRequest.HotelId)){
                    return new HotelsandRoomsResponse()
                    {
                        Message = "Room number already exists"
                    };
                }
                var hotel = new HotelAndRooms()
                {
                    CreatedDate = DateTime.UtcNow,
                    HotelId = hotelsandRoomsRequest.HotelId,
                    Price = hotelsandRoomsRequest.Price,
                    Members = hotelsandRoomsRequest.Members,
                    RoomNo = hotelsandRoomsRequest.RoomNo,
                    RoomType = hotelsandRoomsRequest.RoomType,
                    ModifiedDate= DateTime.UtcNow,
                 
                    
                };
                await _appDbContext.Rooms.AddAsync(hotel);
                await _appDbContext.SaveChangesAsync();
                return new HotelsandRoomsResponse
                {
                    Message = "Hotels and Rooms Created Successfully",
                };
            }
            catch(Exception ex)
            {
                return new HotelsandRoomsResponse()
                {
                    Message = ex.Message,
                };
            }
            
        }
    }
}
