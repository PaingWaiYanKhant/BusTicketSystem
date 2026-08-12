using BusTicketSystem.Database.AppDbContextModels;
using BusTicketSystem.Domain.Features.Booking;
using BusTicketSystem.Domain.Features.BookingSeat;
using BusTicketSystem.Domain.Features.Bus;
using BusTicketSystem.Domain.Features.BusStation;
using BusTicketSystem.Domain.Features.Company;
using BusTicketSystem.Domain.Features.Passenger;
using BusTicketSystem.Domain.Features.Payment;
using BusTicketSystem.Domain.Features.Route;
using BusTicketSystem.Domain.Features.Schedule;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// 1. Register AppDbContext
builder.Services.AddDbContext<AppDbContext>();

// 2. Register all Services (Dependency Injection)
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IBookingSeatService, BookingSeatService>();
builder.Services.AddScoped<IBusService, BusService>();
builder.Services.AddScoped<IBusStationService, BusStationService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IPassengerService, PassengerService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IRouteService, RouteService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();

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