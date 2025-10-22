using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.Models.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelController : ControllerBase
    {
        private readonly IHotelBL _hotelBL;
        public HotelController(IHotelBL hotelBL)
        {
            _hotelBL = hotelBL;
        }
        [HttpPost("AddHotelDetails")]
        public async Task<IActionResult> AddHotelDetails(HotelRequest hotelRequest)
        {
            var result = await _hotelBL.AddHotelDetails(hotelRequest);
            return Ok(result);
        }
        [HttpPut("UpdateHotelDetails/{id}")]
        public async Task<IActionResult> UpdateHotelDetails(int id, HotelRequest hotelRequest)
        {
            var result = await _hotelBL.UpdateHotelDetails(id, hotelRequest);
            return Ok(result);
        }
        [HttpDelete("DeleteHotelDetails/{id}")]
        public async Task<IActionResult> DeleteHotelDetails(int id)
        {
            var result = await _hotelBL.DeleteHotelDetails(id);
            return Ok(result);
        }
    }
}
