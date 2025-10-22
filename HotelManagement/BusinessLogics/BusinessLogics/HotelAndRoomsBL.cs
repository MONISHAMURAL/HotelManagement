using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.BusinessRepository.IBusinessRepositories;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessLogics.BusinessLogics
{
    public class HotelAndRoomsBL:IHotelAndRoomsBL
    {
        private readonly IHotelsAndRoomsBr _hotelsAndRoomsBr;
        public HotelAndRoomsBL(IHotelsAndRoomsBr hotelsAndRoomsBr)
        {
            _hotelsAndRoomsBr = hotelsAndRoomsBr;
        }

        public async Task<HotelsandRoomsResponse> CreateRoomsAvailability(HotelsandRoomsRequest hotelsandRoomsRequest)
        {
            return await _hotelsAndRoomsBr.CreateRoomsAvailability(hotelsandRoomsRequest);
        }


    }
}
