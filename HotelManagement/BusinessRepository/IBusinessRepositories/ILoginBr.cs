using HotelManagement.Models.Request;
using HotelManagement.Models.Response;

namespace HotelManagement.BusinessRepository.IBusinessRepositories
{
    public interface ILoginBr
    {
        Task<LoginResponse> CreateLoginbyUser(LoginRequest loginRequest);
    }
}
