using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessLogics.IBusinessLogics
{
    public interface ILoginBl
    {
        Task<LoginResponse> CreateLoginbyUser(LoginRequest loginRequest);
    }
}
