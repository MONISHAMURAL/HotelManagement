using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.BusinessRepository.IBusinessRepositories;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessLogics.BusinessLogics
{
    public class HotelBL : IHotelBL
    {
        private readonly IHotelBR _hotelBR;

        public HotelBL(IHotelBR hotelBR)
        {
            _hotelBR = hotelBR;
        }

        public async Task<HotelResponse> AddHotelDetails(HotelRequest hotelRequest)
        {
            return await _hotelBR.AddHotelDetails(hotelRequest);
        }
        public async Task<HotelResponse>UpdateHotelDetails(int id, HotelRequest hotelRequest)
        {
            return await _hotelBR.UpdateHotelDetails(id, hotelRequest);
        }
        public async Task<HotelResponse> DeleteHotelDetails(int id)
        {
            return await _hotelBR.DeleteHotelDetails(id);
        }
    }
}
