using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessRepository.IBusinessRepositories
{
    public interface IHotelBR
    {
        Task<HotelResponse> AddHotelDetails(HotelRequest hotelRequest);
        Task<HotelResponse> UpdateHotelDetails(int id, HotelRequest hotelRequest);
        Task<HotelResponse> DeleteHotelDetails(int id);
    }
}
