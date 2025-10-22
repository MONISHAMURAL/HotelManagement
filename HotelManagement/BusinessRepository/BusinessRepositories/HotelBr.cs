using HotelManagement.BusinessRepository.IBusinessRepositories;
using HotelManagement.Data;
using HotelManagement.Models.Entities;
using HotelManagement.Models.Request;
using HotelManagement.Models.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace HotelManagement.BusinessRepository.BusinessRepositories
{
    public class HotelBr : IHotelBR
    {
        private readonly AppDbContext _appDbContext;

        public HotelBr(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<HotelResponse> AddHotelDetails(HotelRequest hotelRequest)
        {
            var res = new HotelResponse();
            try
            {
                if (hotelRequest != null)
                {
                    if (_appDbContext.Hotels.Any(s => s.HotelName == hotelRequest.HotelName && s.Location == hotelRequest.Location))
                    {
                        return new HotelResponse()
                        {
                            Message = "Hotel details already exists",
                            HotelName= hotelRequest.HotelName
                        };
                    }
                   
                        var hotel = new Hotel()
                        {
                            ContactNumber = hotelRequest.ContactNumber,
                            CreatedDate = DateTime.UtcNow,
                            Email = hotelRequest.Email,
                            Location = hotelRequest.Location,
                            HotelName = hotelRequest.HotelName,
                            ModifiedDate =DateTime.UtcNow
                        };

                        await _appDbContext.Hotels.AddAsync(hotel);
                        await _appDbContext.SaveChangesAsync();
                    }
                
                return new HotelResponse()
                {
                    Message = "Hotel details added successfully",
                    HotelName = hotelRequest.HotelName,

                };

            }
            catch (Exception ex)
            {
                var message = $"An error occurred: {ex.Message}";
                Console.WriteLine(message);
            }
            return res;
        }
        public async Task<HotelResponse> UpdateHotelDetails(int id, HotelRequest hotelRequest)
        {
            var res = new HotelResponse();
            {
                try
                {
                    var existing = await _appDbContext.Hotels.FindAsync(id);
                    if (existing != null)
                    {
                        existing.Location = hotelRequest.Location;
                        existing.ModifiedDate =(DateTime.UtcNow);
                        existing.ContactNumber = hotelRequest.ContactNumber;

                    }
                    _appDbContext.Hotels.Update(existing);
                    await _appDbContext.SaveChangesAsync();
                    return new HotelResponse()
                    {
                        HotelName = hotelRequest.HotelName,
                        Message = "Hotel details updated successfully"
                    };
                }
                catch (Exception ex)
                {
                    var message = $"An error occurred: {ex.Message}";
                    Console.WriteLine(message);
                }
                return res;
            }
        }
        public async Task<HotelResponse> DeleteHotelDetails(int id)
        {
            var res = new HotelResponse();
            try
            {
                var existing = await _appDbContext.Hotels.FindAsync(id);
                if (existing != null)
                {
                    _appDbContext.Hotels.Remove(existing);
                    await _appDbContext.SaveChangesAsync();
                    return new HotelResponse()
                    {
                        Message = "Hotel details deleted successfully"
                    };
                }
            }
            catch (Exception ex)
            {
                var message = $"An error occurred: {ex.Message}";
                Console.WriteLine(message);
            }
            return res;
        }

    }
}
