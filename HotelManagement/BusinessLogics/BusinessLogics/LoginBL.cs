using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.BusinessRepository.IBusinessRepositories;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessLogics.BusinessLogics
{
    public class LoginBL:ILoginBl
    {
        private readonly ILoginBr _loginBr;

         public LoginBL(ILoginBr loginBr)
          {
                _loginBr=loginBr;
        }
        public async Task<LoginResponse> CreateLoginbyUser(LoginRequest loginRequest)
        {
            return await _loginBr.CreateLoginbyUser(loginRequest);
        }
    }
}
