using HotelManagement.BusinessRepository.IBusinessRepositories;
using HotelManagement.Data;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.BusinessRepository.BusinessRepositories
{
    public class LoginBr:ILoginBr
    {
        private readonly AppDbContext _context;

        public LoginBr(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LoginResponse> CreateLoginbyUser(LoginRequest loginRequest)
        {
            var res = new LoginResponse();
            try
            {
                if (loginRequest == null)
                {
                    res.Message = "Invalid Request";
                    return res;
                }
                if (loginRequest.Email == null || loginRequest.Password == null)
                {
                    res.Message = "Email and Password are required";
                    return res;
                }
                var user = await _context.SignIns.FirstOrDefaultAsync(u => (u.Email == loginRequest.Email || u.Phone==loginRequest.Phone)&& u.Password == loginRequest.Password);
                if (user == null)
                {
                    res.Message = "Invalid Email or Password";
                    return res;
                }

                return new LoginResponse()
                {
                    Message = "Login Done Successful",
                    UserName = user.Username,
                };
            }
            catch (Exception ex)
            {
                res.Message = $"An error occurred: {ex.Message}";
                return res;
            }
        }
    }
}
