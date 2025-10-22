using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessLogics.IBusinessLogics
{
    public interface ISignUpBl
    {
       Task <SignInResponse> AddUsers(SignInRequest signInRequest);
         Task<SignInResponse> UpdateUsers(int id, SignInRequest signInRequest);
        Task<SignInResponse> DeleteUsers(int id);

    }
}
