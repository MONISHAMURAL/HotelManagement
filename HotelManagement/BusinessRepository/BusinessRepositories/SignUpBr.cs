using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.Data;
using HotelManagement.Models.Entities;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.BusinessLogics.BusinessLogics
{
    public class SignUpBr:ISignUpBr
    {
        private readonly AppDbContext _context;

        public SignUpBr(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SignInResponse> AddUsers(SignInRequest signInRequest)
        {
            var res = new SignInResponse();
            try
            {
                if (signInRequest == null)
                {
                    res.Message = "Invalid Request";
                    return res;
                }
                if (signInRequest.Email == null)
                {
                    res.Message = "Email is required";
                }
                if(signInRequest.Password!=signInRequest.confirmPassword)
                {
                    res.Message = "Password and Confirm Password do not match";
                    return res;
                }
                if (res != null)
                {
                    if(_context.SignIns.Any(u => u.Email == signInRequest.Email))
                    {
                        res.Message = "Email already exists";
                        res.Username=signInRequest.Username;
                        return res;
                    }
                    var user = new SignIn()
                    {
                        confirmPassword = signInRequest.confirmPassword,
                        Email = signInRequest.Email,
                        Password = signInRequest.Password,
                        Phone = signInRequest.Phone,
                        Username = signInRequest.Username,
                        IsActive = signInRequest.IsActive,
                        CreatedAt = DateTime.UtcNow,
                        ModifiedBy= signInRequest.ModifiedBy,
                        UpdatedAt = signInRequest.UpdatedAt


                    };
                    

                    _context.SignIns.Add(user);
                    await _context.SaveChangesAsync();
                }
                    return new SignInResponse()
                    {
                        Message = "User added successfully",
                        Username=signInRequest.Username
                    };
                
                
            }
            catch (Exception ex)
            {
                res.Message = ex.Message;
                return res;

            }
        }
        public async Task<SignInResponse>UpdateUsers(int id,SignInRequest signInRequest)
        {
            var res = new SignInResponse();
            try
            {
                if (signInRequest == null)
                {
                    res.Message = "Invalid Request";
                    return res;
                }
                var existingUser = await _context.SignIns.FindAsync(id);
                if (existingUser == null)
                {
                    res.Message = "User not found";
                    return res;
                }
                if (signInRequest.Password != signInRequest.confirmPassword)
                {
                    res.Message = "Password and Confirm Password do not match";
                    return res;
                }
                //existingUser.Username = signInRequest.Username;
                existingUser.Password = signInRequest.Password;
                //existingUser.Email = signInRequest.Email;
                existingUser.Phone = signInRequest.Phone;
                existingUser.confirmPassword = signInRequest.confirmPassword;
                existingUser.IsActive = signInRequest.IsActive;
                existingUser.UpdatedAt = DateTime.UtcNow;
                existingUser.ModifiedBy = signInRequest.ModifiedBy;

                _context.SignIns.Update(existingUser);
                await _context.SaveChangesAsync();
                return new SignInResponse()
                {
                    Message = "User updated successfully",
                    Username=signInRequest.Username
                };
            }
            catch (Exception ex)
            {
                res.Message = ex.Message;
                return res;
            }
        }
        public async Task<SignInResponse> DeleteUsers(int id)
        {
            var res = new SignInResponse();
            try
            {
                var existingUser = await _context.SignIns.FindAsync(id);
                if (existingUser == null)
                {
                    res.Message = "User not found";
                    return res;
                }
                _context.SignIns.Remove(existingUser);
                await _context.SaveChangesAsync();
                return new SignInResponse()
                {
                    Message = "User deleted successfully",
                    Username=existingUser.Username
                };
            }
            catch (Exception ex)
            {
                res.Message = ex.Message;
                return res;
            }
        }

    }
}
