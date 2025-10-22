using HotelManagement.Models.Entities;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessRepository.IBusinessRepositories
{
    public interface IHotelsAndRoomsBr
    {
        Task<HotelsandRoomsResponse> CreateRoomsAvailability(HotelsandRoomsRequest hotelsandRoomsRequest);
        //Task<HotelAndRooms>GetRoomsAvailabilityByhotelId(int hotelId);
        //Task<HotelsandRoomsResponse>UpdateRoomsAvailabilityByhotelId(int hotelId,HotelsandRoomsRequest hotelsandRoomsRequest);
    }
}
