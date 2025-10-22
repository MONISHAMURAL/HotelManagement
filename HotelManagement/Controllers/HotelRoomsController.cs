using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.Models.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelRoomsController : ControllerBase
    {
        private readonly IHotelAndRoomsBL _hotelAndRoomsBL;

        public HotelRoomsController(IHotelAndRoomsBL hotelAndRoomsBL)
        {
            _hotelAndRoomsBL = hotelAndRoomsBL;
        }
        [HttpPost("createHotelRooms")]
        public async Task<IActionResult> CreateHotelRooms([FromBody] HotelsandRoomsRequest hotelsandRoomsRequest)
        {
            var result = await _hotelAndRoomsBL.CreateRoomsAvailability(hotelsandRoomsRequest);
            if (result == null)
            {
                return BadRequest("Failed to create hotel rooms.");
            }
            return Ok(result);
        }
    }
}
