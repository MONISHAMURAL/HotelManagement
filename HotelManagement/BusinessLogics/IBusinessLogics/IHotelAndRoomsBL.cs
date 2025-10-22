using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessLogics.IBusinessLogics
{
    public interface IHotelAndRoomsBL
    {
        Task<HotelsandRoomsResponse> CreateRoomsAvailability(HotelsandRoomsRequest hotelsandRoomsRequest);
    }
}
