using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessLogics.IBusinessLogics
{
    public interface IBookingBL
    {
        Task<BookingResponse> AddBooking(BookingRequest bookingRequest);
    }
}
