using HotelManagement.BusinessRepository.IBusinessRepositories;
using HotelManagement.Data;
using HotelManagement.Models.Entities;
using HotelManagement.Models.Enum;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.BusinessRepository.BusinessRepositories
{
    public class BookingBr : IBookingBr
    {
        private readonly AppDbContext _appDbContext;

        public BookingBr(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<BookingResponse> AddBooking(BookingRequest bookingRequest)
        {
            var responses = new BookingResponse();
            try
            {
                if (bookingRequest.CheckInDate == null && bookingRequest.SignInId == null)
                {
                    return new BookingResponse()
                    {
                        Message = "CheckInDate and UserId cannot be null"
                    };
                }
                if (await _appDbContext.Bookings.AnyAsync(x => x.CheckInDate == bookingRequest.CheckInDate) && await _appDbContext.SignIns.AnyAsync(x => x.Id == bookingRequest.SignInId))
                    return new BookingResponse()
                    {
                        Message = "User already booked"
                    };

                var rooms = await _appDbContext.Rooms.FirstOrDefaultAsync(x => x.RoomType == bookingRequest.RoomType && x.Id == bookingRequest.RoomId);
                {
                    if (rooms == null && _appDbContext.Bookings.Any(x => x.CheckInDate == bookingRequest.CheckInDate))
                    {
                        return new BookingResponse()
                        {
                            Message = "Room not available"
                        };
                    }
                }
                var price=await _appDbContext.Rooms.Where(x=>x.Id==bookingRequest.RoomId).Select(x=>x.Price).FirstOrDefaultAsync();

                var Days = (bookingRequest.CheckOutDate.ToDateTime(new TimeOnly()) - bookingRequest.CheckInDate.ToDateTime(new TimeOnly())).Days;
                var totalPrice = price * Days * bookingRequest.NumberOfGuests;

                var res = new Booking()
                {
                    SignInId = bookingRequest.SignInId,
                    RoomId = bookingRequest.RoomId,
                    CheckInDate = bookingRequest.CheckInDate,
                    CheckOutDate = bookingRequest.CheckOutDate,
                    NumberOfGuests = bookingRequest.NumberOfGuests,
                    RoomType = bookingRequest.RoomType,
                    TotalPrice = (decimal)totalPrice,
                    BookingStatus = status.InProgress
                };

                await _appDbContext.Bookings.AddAsync(res);
                await _appDbContext.SaveChangesAsync();
                return new BookingResponse()
                {
                    Message = "Booking is done Successfully"
                };

            }
            catch (Exception ex)
            {
                responses.Message = ex.Message;
            }

            return responses;
        }


       
    }
}
