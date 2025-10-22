using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessRepository.IBusinessRepositories
{
    public interface IBookingBr
    {
        Task<BookingResponse> AddBooking(BookingRequest bookingRequest);
    }
}
