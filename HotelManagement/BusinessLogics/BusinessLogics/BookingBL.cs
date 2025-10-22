using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.BusinessRepository.BusinessRepositories;
using HotelManagement.BusinessRepository.IBusinessRepositories;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessLogics.BusinessLogics
{
    public class BookingBL:IBookingBL
    {
        private readonly IBookingBr _bookingBr;
        public BookingBL(IBookingBr bookingBr)
        {
            _bookingBr = bookingBr;
        }
        public async Task<BookingResponse> AddBooking(BookingRequest bookingRequest)
        {
            return await _bookingBr.AddBooking(bookingRequest);
        }


    }
}
