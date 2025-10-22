using HotelManagement.BusinessLogics.BusinessLogics;
using HotelManagement.BusinessLogics.IBusinessLogics;
using HotelManagement.BusinessRepository.BusinessRepositories;
using HotelManagement.BusinessRepository.IBusinessRepositories;
using HotelManagement.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();


builder.Services.AddTransient<ISignUpBr, SignUpBr>();
builder.Services.AddTransient<ISignUpBl, SignUpBl>();

builder.Services.AddTransient<ILoginBr, LoginBr>();
builder.Services.AddTransient<ILoginBl, LoginBL>();

builder.Services.AddTransient<IHotelBR, HotelBr>();
builder.Services.AddTransient<IHotelBL, HotelBL>();

builder.Services.AddTransient<IHotelsAndRoomsBr, HotelAndRoomsBr>();
builder.Services.AddTransient<IHotelAndRoomsBL, HotelAndRoomsBL>();

builder.Services.AddTransient<IBookingBr, BookingBr>();
builder.Services.AddTransient<IBookingBL, BookingBL>();


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
