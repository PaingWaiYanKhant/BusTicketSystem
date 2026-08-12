using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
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

namespace BusTicketSystem.WinFormsApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();
            ConfigureServices(services);

            using (ServiceProvider serviceProvider = services.BuildServiceProvider())
            {
                var loginForm = serviceProvider.GetRequiredService<LoginForm>();
                Application.Run(loginForm);
            }
        }

        private static void ConfigureServices(ServiceCollection services)
        {
            // Configure DbContext
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer("Server=LEO\\SQLEXPRESS;Database=OnlineBusTicketDB;User Id=sa;Password=Admin123!@#;TrustServerCertificate=True;");
            });

            // Register Services
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IBookingSeatService, BookingSeatService>();
            services.AddScoped<IBusService, BusService>();
            services.AddScoped<IBusStationService, BusStationService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IPassengerService, PassengerService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IRouteService, RouteService>();
            services.AddScoped<IScheduleService, ScheduleService>();

            // Register Forms
            services.AddTransient<LoginForm>();
            services.AddTransient<AdminMainForm>();
            services.AddTransient<UserMainForm>();
        }
    }
}