using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessLogics.BusinessLogics
{
    public class SignUpBl:ISignUpBl
    {
        private readonly ISignUpBr _signInBr;
       public SignUpBl(ISignUpBr signInBr)
        {
            _signInBr=signInBr;
        }
        public async Task<SignInResponse> AddUsers(SignInRequest signInRequest)
        {
            return await _signInBr.AddUsers(signInRequest);
        }
        public async Task<SignInResponse> UpdateUsers(int id,SignInRequest signInRequest)
        {
            return await _signInBr.UpdateUsers(id,signInRequest);
        }
        public async Task<SignInResponse> DeleteUsers(int id)
        {
            return await _signInBr.DeleteUsers(id);
        }
    }
}
