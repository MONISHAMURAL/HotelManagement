using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.Models.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingBL _bookingBL;
        public BookingController(IBookingBL bookingBL)
        {
            _bookingBL = bookingBL;
        }
        [HttpPost("AddBooking")]
        public async Task<IActionResult> AddBooking(BookingRequest bookingRequest)
        {
            try
            {
                var result = await _bookingBL.AddBooking(bookingRequest);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
