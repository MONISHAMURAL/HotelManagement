using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace HotelManagement.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]

    public class BasicInformationController : ControllerBase
    {
        private readonly ISignUpBl _signInBl;
        private readonly ILoginBl _loginBl;

        public BasicInformationController(ISignUpBl signInBl, ILoginBl loginBl)
        {
            _signInBl = signInBl;
            _loginBl = loginBl;
        }

        [HttpPost("CreateSignInUser")]
        public async Task<IActionResult> AddUser(SignInRequest signInRequest)
        {
            try
            {
                var res = await _signInBl.AddUsers(signInRequest);
                if (res == null) {
                    return NotFound();
                }
                return Ok(res);
            }
            catch (Exception ex) {
                return BadRequest(ex);
                }
        }
        [HttpPut("UpdateUserSignInById")]
        public async Task<IActionResult> UpdateUser(int id, SignInRequest signInRequest)
        {
            try
            {
                var res = await _signInBl.UpdateUsers(id,signInRequest);
                if (res == null)
                {
                    return NotFound();
                }
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [HttpPut("DeleteUserSignInById")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var res = await _signInBl.DeleteUsers(id);
                if (res == null)
                {
                    return NotFound();
                }
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [HttpPost("CreateLoginByUser")]
        public async Task<IActionResult> CreateLogin(LoginRequest loginRequest)
        {
            try
            {
                var res = await _loginBl.CreateLoginbyUser(loginRequest);
                if (res == null)
                {
                    return NotFound();
                }
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

    }
}
