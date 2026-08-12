using System;
using System.Collections.Generic;
using System.Linq;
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
using BusTicketSystem.Domain.Models.Booking;
using BusTicketSystem.Domain.Models.BookingSeat;
using BusTicketSystem.Domain.Models.Bus;
using BusTicketSystem.Domain.Models.BusStation;
using BusTicketSystem.Domain.Models.Company;
using BusTicketSystem.Domain.Models.Passenger;
using BusTicketSystem.Domain.Models.Payment;
using BusTicketSystem.Domain.Models.Route;
using BusTicketSystem.Domain.Models.Schedule;

namespace BusTicketSystem.ConsoleApp
{
    internal class Program
    {
        private static AppDbContext _context = null!;
        private static ICompanyService _companyService = null!;
        private static IBusService _busService = null!;
        private static IBusStationService _busStationService = null!;
        private static IRouteService _routeService = null!;
        private static IScheduleService _scheduleService = null!;
        private static IPassengerService _passengerService = null!;
        private static IBookingService _bookingService = null!;
        private static IBookingSeatService _bookingSeatService = null!;
        private static IPaymentService _paymentService = null!;

        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("    Welcome to Online Bus Ticket System CLI App   ");
            Console.WriteLine("==================================================");

            try
            {
                _context = new AppDbContext();
                _companyService = new CompanyService(_context);
                _busService = new BusService(_context);
                _busStationService = new BusStationService(_context);
                _routeService = new RouteService(_context);
                _scheduleService = new ScheduleService(_context);
                _passengerService = new PassengerService(_context);
                _bookingService = new BookingService(_context);
                _bookingSeatService = new BookingSeatService(_context);
                _paymentService = new PaymentService(_context);

                // Warm up connection
                _context.Database.CanConnect();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Database initialization failed. Please check connection string.\nError: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return;
            }

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== MAIN MENU ===");
                Console.ResetColor();
                Console.WriteLine("1. Manage Companies (Operators)");
                Console.WriteLine("2. Manage Buses");
                Console.WriteLine("3. Manage Bus Stations");
                Console.WriteLine("4. Manage Routes");
                Console.WriteLine("5. Manage Schedules");
                Console.WriteLine("6. Manage Passengers");
                Console.WriteLine("7. Manage Bookings");
                Console.WriteLine("8. Manage Booking Seats");
                Console.WriteLine("9. Manage Payments");
                Console.WriteLine("0. Exit");
                Console.Write("Select option: ");

                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ManageCompanies(); break;
                    case "2": ManageBuses(); break;
                    case "3": ManageBusStations(); break;
                    case "4": ManageRoutes(); break;
                    case "5": ManageSchedules(); break;
                    case "6": ManagePassengers(); break;
                    case "7": ManageBookings(); break;
                    case "8": ManageBookingSeats(); break;
                    case "9": ManagePayments(); break;
                    case "0": exit = true; break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Invalid option. Try again.");
                        Console.ResetColor();
                        break;
                }
            }
        }

        #region Helpers
        private static string ReadString(string prompt, bool required = true)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(input)) return input;
                if (!required) return string.Empty;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Value is required.");
                Console.ResetColor();
            }
        }

        private static int ReadInt(string prompt, int? defaultValue = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input) && defaultValue.HasValue) return defaultValue.Value;
                if (int.TryParse(input, out int result)) return result;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid integer. Please enter a valid number.");
                Console.ResetColor();
            }
        }

        private static decimal ReadDecimal(string prompt, decimal? defaultValue = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input) && defaultValue.HasValue) return defaultValue.Value;
                if (decimal.TryParse(input, out decimal result)) return result;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid decimal. Please enter a valid number.");
                Console.ResetColor();
            }
        }

        private static DateTime ReadDateTime(string prompt, string format = "yyyy-MM-dd HH:mm")
        {
            while (true)
            {
                Console.Write($"{prompt} ({format}): ");
                string? input = Console.ReadLine()?.Trim();
                if (DateTime.TryParseExact(input, format, null, System.Globalization.DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
                if (DateTime.TryParse(input, out DateTime defaultResult))
                {
                    return defaultResult;
                }
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Invalid date format. Expected standard formats or '{format}'.");
                Console.ResetColor();
            }
        }

        private static void ShowResult(bool isSuccess, string message)
        {
            if (isSuccess)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"SUCCESS: {message}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"ERROR: {message}");
            }
            Console.ResetColor();
        }
        #endregion

        #region Manage Companies
        private static void ManageCompanies()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Company Management ---");
                Console.WriteLine("1. List All");
                Console.WriteLine("2. Create");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");
                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        var list = _companyService.GetList(new CompanyListRequestModel { PageNo = 1, PageSize = 100 });
                        if (list.IsSuccess && list.Data != null)
                        {
                            Console.WriteLine("ID\tCompany Name\tContact Phone");
                            Console.WriteLine("---------------------------------------------");
                            foreach (var c in list.Data)
                            {
                                Console.WriteLine($"{c.OperatorId}\t{c.CompanyName}\t{c.ContactPhone}");
                            }
                        }
                        else ShowResult(false, list.Message);
                        break;
                    case "2":
                        var name = ReadString("Company Name: ");
                        var phone = ReadString("Contact Phone (optional): ", required: false);
                        var createRes = _companyService.Create(new CompanyCreateRequestModel { CompanyName = name, ContactPhone = string.IsNullOrEmpty(phone) ? null : phone });
                        ShowResult(createRes.IsSuccess, createRes.Message);
                        break;
                    case "3":
                        var idToEdit = ReadInt("Enter Operator ID to Edit: ");
                        var existing = _companyService.GetDetail(new CompanyDetailRequestModel { OperatorId = idToEdit });
                        if (!existing.IsSuccess || existing.Data == null)
                        {
                            ShowResult(false, "Company not found.");
                            break;
                        }
                        var newName = ReadString($"New Company Name [{existing.Data.CompanyName}]: ", required: false);
                        if (string.IsNullOrEmpty(newName)) newName = existing.Data.CompanyName;
                        var newPhone = ReadString($"New Phone [{existing.Data.ContactPhone}]: ", required: false);
                        if (string.IsNullOrEmpty(newPhone)) newPhone = existing.Data.ContactPhone;

                        var editRes = _companyService.Update(new CompanyEditRequestModel { OperatorId = idToEdit, CompanyName = newName, ContactPhone = newPhone });
                        ShowResult(editRes.IsSuccess, editRes.Message);
                        break;
                    case "4":
                        var idToDelete = ReadInt("Enter Operator ID to Delete: ");
                        var deleteRes = _companyService.Delete(new CompanyDeleteRequestModel { OperatorId = idToDelete });
                        ShowResult(deleteRes.IsSuccess, deleteRes.Message);
                        break;
                    case "5": back = true; break;
                }
            }
        }
        #endregion

        #region Manage Buses
        private static void ManageBuses()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Bus Management ---");
                Console.WriteLine("1. List All");
                Console.WriteLine("2. Create");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");
                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        var list = _busService.GetList(new BusListRequestModel { PageNo = 1, PageSize = 100 });
                        if (list.IsSuccess && list.Data != null)
                        {
                            Console.WriteLine("ID\tName\tType\tPlate No\tSeats\tOperator ID");
                            Console.WriteLine("-----------------------------------------------------------------");
                            foreach (var b in list.Data)
                            {
                                Console.WriteLine($"{b.BusId}\t{b.BusName}\t{b.BusType}\t{b.PlateNumber}\t{b.TotalSeats}\t{b.OperatorId}");
                            }
                        }
                        else ShowResult(false, list.Message);
                        break;
                    case "2":
                        var opId = ReadInt("Operator ID: ");
                        var bName = ReadString("Bus Name: ");
                        var bType = ReadString("Bus Type (VIP/Normal): ");
                        var pNum = ReadString("Plate Number: ");
                        var tSeats = ReadInt("Total Seats: ");
                        var createRes = _busService.Create(new BusCreateRequestModel { OperatorId = opId, BusName = bName, BusType = bType, PlateNumber = pNum, TotalSeats = tSeats });
                        ShowResult(createRes.IsSuccess, createRes.Message);
                        break;
                    case "3":
                        var idToEdit = ReadInt("Enter Bus ID to Edit: ");
                        var existing = _busService.GetDetail(new BusDetailRequestModel { BusId = idToEdit });
                        if (!existing.IsSuccess || existing.Data == null)
                        {
                            ShowResult(false, "Bus not found.");
                            break;
                        }
                        var newOpId = ReadInt($"New Operator ID [{existing.Data.OperatorId}]: ", existing.Data.OperatorId);
                        var newName = ReadString($"New Bus Name [{existing.Data.BusName}]: ", required: false);
                        if (string.IsNullOrEmpty(newName)) newName = existing.Data.BusName;
                        var newType = ReadString($"New Bus Type [{existing.Data.BusType}]: ", required: false);
                        if (string.IsNullOrEmpty(newType)) newType = existing.Data.BusType;
                        var newPlate = ReadString($"New Plate Number [{existing.Data.PlateNumber}]: ", required: false);
                        if (string.IsNullOrEmpty(newPlate)) newPlate = existing.Data.PlateNumber;
                        var newSeats = ReadInt($"New Total Seats [{existing.Data.TotalSeats}]: ", existing.Data.TotalSeats);

                        var editRes = _busService.Update(new BusEditRequestModel { BusId = idToEdit, OperatorId = newOpId, BusName = newName, BusType = newType, PlateNumber = newPlate, TotalSeats = newSeats });
                        ShowResult(editRes.IsSuccess, editRes.Message);
                        break;
                    case "4":
                        var idToDelete = ReadInt("Enter Bus ID to Delete: ");
                        var deleteRes = _busService.Delete(new BusDeleteRequestModel { BusId = idToDelete });
                        ShowResult(deleteRes.IsSuccess, deleteRes.Message);
                        break;
                    case "5": back = true; break;
                }
            }
        }
        #endregion

        #region Manage Bus Stations
        private static void ManageBusStations()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Bus Station Management ---");
                Console.WriteLine("1. List All");
                Console.WriteLine("2. Create");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");
                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        var list = _busStationService.GetList(new BusStationListRequestModel { PageNo = 1, PageSize = 100 });
                        if (list.IsSuccess && list.Data != null)
                        {
                            Console.WriteLine("ID\tCity Name\tTerminal Name");
                            Console.WriteLine("---------------------------------------------");
                            foreach (var s in list.Data)
                            {
                                Console.WriteLine($"{s.LocationId}\t{s.CityName}\t{s.TerminalName}");
                            }
                        }
                        else ShowResult(false, list.Message);
                        break;
                    case "2":
                        var city = ReadString("City Name: ");
                        var terminal = ReadString("Terminal Name (optional): ", required: false);
                        var createRes = _busStationService.Create(new BusStationCreateRequestModel { CityName = city, TerminalName = string.IsNullOrEmpty(terminal) ? null : terminal });
                        ShowResult(createRes.IsSuccess, createRes.Message);
                        break;
                    case "3":
                        var idToEdit = ReadInt("Enter Location ID to Edit: ");
                        var existing = _busStationService.GetDetail(new BusStationDetailRequestModel { LocationId = idToEdit });
                        if (!existing.IsSuccess || existing.Data == null)
                        {
                            ShowResult(false, "Bus Station not found.");
                            break;
                        }
                        var newCity = ReadString($"New City Name [{existing.Data.CityName}]: ", required: false);
                        if (string.IsNullOrEmpty(newCity)) newCity = existing.Data.CityName;
                        var newTerminal = ReadString($"New Terminal Name [{existing.Data.TerminalName}]: ", required: false);
                        if (string.IsNullOrEmpty(newTerminal)) newTerminal = existing.Data.TerminalName;

                        var editRes = _busStationService.Update(new BusStationEditRequestModel { LocationId = idToEdit, CityName = newCity, TerminalName = newTerminal });
                        ShowResult(editRes.IsSuccess, editRes.Message);
                        break;
                    case "4":
                        var idToDelete = ReadInt("Enter Location ID to Delete: ");
                        var deleteRes = _busStationService.Delete(new BusStationDeleteRequestModel { LocationId = idToDelete });
                        ShowResult(deleteRes.IsSuccess, deleteRes.Message);
                        break;
                    case "5": back = true; break;
                }
            }
        }
        #endregion

        #region Manage Routes
        private static void ManageRoutes()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Route Management ---");
                Console.WriteLine("1. List All");
                Console.WriteLine("2. Create");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");
                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        var list = _routeService.GetList(new RouteListRequestModel { PageNo = 1, PageSize = 100 });
                        if (list.IsSuccess && list.Data != null)
                        {
                            Console.WriteLine("ID\tDeparture Location ID\tArrival Location ID\tDistance (KM)");
                            Console.WriteLine("-----------------------------------------------------------------");
                            foreach (var r in list.Data)
                            {
                                Console.WriteLine($"{r.RouteId}\t{r.DepartureLocationId}\t\t\t{r.ArrivalLocationId}\t\t\t{r.DistanceKm}");
                            }
                        }
                        else ShowResult(false, list.Message);
                        break;
                    case "2":
                        var depId = ReadInt("Departure Location ID: ");
                        var arrId = ReadInt("Arrival Location ID: ");
                        var dist = ReadInt("Distance KM (optional): ", defaultValue: 0);
                        var createRes = _routeService.Create(new RouteCreateRequestModel { DepartureLocationId = depId, ArrivalLocationId = arrId, DistanceKm = dist == 0 ? null : dist });
                        ShowResult(createRes.IsSuccess, createRes.Message);
                        break;
                    case "3":
                        var idToEdit = ReadInt("Enter Route ID to Edit: ");
                        var existing = _routeService.GetDetail(new RouteDetailRequestModel { RouteId = idToEdit });
                        if (!existing.IsSuccess || existing.Data == null)
                        {
                            ShowResult(false, "Route not found.");
                            break;
                        }
                        var newDepId = ReadInt($"New Departure Location ID [{existing.Data.DepartureLocationId}]: ", existing.Data.DepartureLocationId);
                        var newArrId = ReadInt($"New Arrival Location ID [{existing.Data.ArrivalLocationId}]: ", existing.Data.ArrivalLocationId);
                        var newDist = ReadInt($"New Distance KM [{existing.Data.DistanceKm}]: ", existing.Data.DistanceKm ?? 0);

                        var editRes = _routeService.Update(new RouteEditRequestModel { RouteId = idToEdit, DepartureLocationId = newDepId, ArrivalLocationId = newArrId, DistanceKm = newDist == 0 ? null : newDist });
                        ShowResult(editRes.IsSuccess, editRes.Message);
                        break;
                    case "4":
                        var idToDelete = ReadInt("Enter Route ID to Delete: ");
                        var deleteRes = _routeService.Delete(new RouteDeleteRequestModel { RouteId = idToDelete });
                        ShowResult(deleteRes.IsSuccess, deleteRes.Message);
                        break;
                    case "5": back = true; break;
                }
            }
        }
        #endregion

        #region Manage Schedules
        private static void ManageSchedules()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Schedule Management ---");
                Console.WriteLine("1. List All");
                Console.WriteLine("2. Create");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");
                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        var list = _scheduleService.GetList(new ScheduleListRequestModel { PageNo = 1, PageSize = 100 });
                        if (list.IsSuccess && list.Data != null)
                        {
                            Console.WriteLine("ID\tRoute ID\tBus ID\tDeparture Time\t\tArrival Time\t\tPrice\tStatus");
                            Console.WriteLine("-------------------------------------------------------------------------------------------------");
                            foreach (var s in list.Data)
                            {
                                Console.WriteLine($"{s.ScheduleId}\t{s.RouteId}\t\t{s.BusId}\t{s.DepartureDateTime:yyyy-MM-dd HH:mm}\t{s.ArrivalDateTime:yyyy-MM-dd HH:mm}\t{s.TicketPrice}\t{s.Status}");
                            }
                        }
                        else ShowResult(false, list.Message);
                        break;
                    case "2":
                        var rId = ReadInt("Route ID: ");
                        var bId = ReadInt("Bus ID: ");
                        var depTime = ReadDateTime("Departure Date & Time");
                        var arrTime = ReadDateTime("Arrival Date & Time");
                        var price = ReadDecimal("Ticket Price: ");
                        var status = ReadString("Status (e.g. Scheduled, Cancelled): ", required: false);

                        var createRes = _scheduleService.Create(new ScheduleCreateRequestModel
                        {
                            RouteId = rId,
                            BusId = bId,
                            DepartureDateTime = depTime,
                            ArrivalDateTime = arrTime,
                            TicketPrice = price,
                            Status = string.IsNullOrEmpty(status) ? "Scheduled" : status
                        });
                        ShowResult(createRes.IsSuccess, createRes.Message);
                        break;
                    case "3":
                        var idToEdit = ReadInt("Enter Schedule ID to Edit: ");
                        var existing = _scheduleService.GetDetail(new ScheduleDetailRequestModel { ScheduleId = idToEdit });
                        if (!existing.IsSuccess || existing.Data == null)
                        {
                            ShowResult(false, "Schedule not found.");
                            break;
                        }
                        var newRId = ReadInt($"New Route ID [{existing.Data.RouteId}]: ", existing.Data.RouteId);
                        var newBId = ReadInt($"New Bus ID [{existing.Data.BusId}]: ", existing.Data.BusId);
                        var newDepTime = ReadDateTime($"New Departure Date & Time [{existing.Data.DepartureDateTime:yyyy-MM-dd HH:mm}]");
                        var newArrTime = ReadDateTime($"New Arrival Date & Time [{existing.Data.ArrivalDateTime:yyyy-MM-dd HH:mm}]");
                        var newPrice = ReadDecimal($"New Ticket Price [{existing.Data.TicketPrice}]: ", existing.Data.TicketPrice);
                        var newStatus = ReadString($"New Status [{existing.Data.Status}]: ", required: false);
                        if (string.IsNullOrEmpty(newStatus)) newStatus = existing.Data.Status;

                        var editRes = _scheduleService.Update(new ScheduleEditRequestModel
                        {
                            ScheduleId = idToEdit,
                            RouteId = newRId,
                            BusId = newBId,
                            DepartureDateTime = newDepTime,
                            ArrivalDateTime = newArrTime,
                            TicketPrice = newPrice,
                            Status = newStatus
                        });
                        ShowResult(editRes.IsSuccess, editRes.Message);
                        break;
                    case "4":
                        var idToDelete = ReadInt("Enter Schedule ID to Delete: ");
                        var deleteRes = _scheduleService.Delete(new ScheduleDeleteRequestModel { ScheduleId = idToDelete });
                        ShowResult(deleteRes.IsSuccess, deleteRes.Message);
                        break;
                    case "5": back = true; break;
                }
            }
        }
        #endregion

        #region Manage Passengers
        private static void ManagePassengers()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Passenger Management ---");
                Console.WriteLine("1. List All");
                Console.WriteLine("2. Create");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");
                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        var list = _passengerService.GetPassengers(new PassengerListRequestModel { PageNo = 1, PageSize = 100 });
                        if (list.IsSuccess && list.Data != null)
                        {
                            Console.WriteLine("ID\tName\tPhone\tNRC Number");
                            Console.WriteLine("---------------------------------------------");
                            foreach (var p in list.Data)
                            {
                                Console.WriteLine($"{p.PassengerId}\t{p.Name}\t{p.Phone}\t{p.Nrcnumber}");
                            }
                        }
                        else ShowResult(false, list.Message);
                        break;
                    case "2":
                        var name = ReadString("Passenger Name: ");
                        var phone = ReadString("Phone: ");
                        var nrc = ReadString("NRC Number: ");
                        var createRes = _passengerService.CreatePassenger(new PassengerCreateRequestModel { Name = name, Phone = phone, Nrcnumber = nrc });
                        ShowResult(createRes.IsSuccess, createRes.Message);
                        break;
                    case "3":
                        var idToEdit = ReadInt("Enter Passenger ID to Edit: ");
                        var existing = _passengerService.GetPassengerDetail(new PassengerDetailRequestModel { PassengerId = idToEdit });
                        if (!existing.IsSuccess || existing.Data == null)
                        {
                            ShowResult(false, "Passenger not found.");
                            break;
                        }
                        var newName = ReadString($"New Passenger Name [{existing.Data.Name}]: ", required: false);
                        if (string.IsNullOrEmpty(newName)) newName = existing.Data.Name;
                        var newPhone = ReadString($"New Phone [{existing.Data.Phone}]: ", required: false);
                        if (string.IsNullOrEmpty(newPhone)) newPhone = existing.Data.Phone;
                        var newNrc = ReadString($"New NRC [{existing.Data.Nrcnumber}]: ", required: false);
                        if (string.IsNullOrEmpty(newNrc)) newNrc = existing.Data.Nrcnumber;

                        var editRes = _passengerService.UpdatePassenger(new PassengerEditRequestModel { PassengerId = idToEdit, Name = newName, Phone = newPhone, Nrcnumber = newNrc });
                        ShowResult(editRes.IsSuccess, editRes.Message);
                        break;
                    case "4":
                        var idToDelete = ReadInt("Enter Passenger ID to Delete: ");
                        var deleteRes = _passengerService.DeletePassenger(new PassengerDeleteRequestModel { PassengerId = idToDelete });
                        ShowResult(deleteRes.IsSuccess, deleteRes.Message);
                        break;
                    case "5": back = true; break;
                }
            }
        }
        #endregion

        #region Manage Bookings
        private static void ManageBookings()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Booking Management ---");
                Console.WriteLine("1. List All");
                Console.WriteLine("2. Create");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");
                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        var list = _bookingService.GetBookings(new BookingListRequestModel { PageNo = 1, PageSize = 100 });
                        if (list.IsSuccess && list.Data != null)
                        {
                            Console.WriteLine("ID\tPassenger ID\tSchedule ID\tTotal Amount\tStatus\tBooking Date");
                            Console.WriteLine("-----------------------------------------------------------------------------");
                            foreach (var b in list.Data)
                            {
                                Console.WriteLine($"{b.BookingId}\t{b.PassengerId}\t\t{b.ScheduleId}\t\t{b.TotalAmount}\t\t{b.Status}\t{b.BookingDate:yyyy-MM-dd HH:mm}");
                            }
                        }
                        else ShowResult(false, list.Message);
                        break;
                    case "2":
                        var passId = ReadInt("Passenger ID: ");
                        var schedId = ReadInt("Schedule ID: ");
                        var amt = ReadDecimal("Total Amount: ");
                        var status = ReadString("Status (e.g. Pending, Confirmed): ", required: false);
                        var createRes = _bookingService.CreateBooking(new BookingCreateRequestModel { PassengerId = passId, ScheduleId = schedId, TotalAmount = amt, Status = string.IsNullOrEmpty(status) ? "Pending" : status });
                        ShowResult(createRes.IsSuccess, createRes.Message);
                        break;
                    case "3":
                        var idToEdit = ReadInt("Enter Booking ID to Edit: ");
                        var existing = _bookingService.GetBookingDetail(new BookingDetailRequestModel { BookingId = idToEdit });
                        if (!existing.IsSuccess || existing.Data == null)
                        {
                            ShowResult(false, "Booking not found.");
                            break;
                        }
                        var newPassId = ReadInt($"New Passenger ID [{existing.Data.PassengerId}]: ", existing.Data.PassengerId);
                        var newSchedId = ReadInt($"New Schedule ID [{existing.Data.ScheduleId}]: ", existing.Data.ScheduleId);
                        var newAmt = ReadDecimal($"New Total Amount [{existing.Data.TotalAmount}]: ", existing.Data.TotalAmount);
                        var newStatus = ReadString($"New Status [{existing.Data.Status}]: ", required: false);
                        if (string.IsNullOrEmpty(newStatus)) newStatus = existing.Data.Status;

                        var editRes = _bookingService.UpdateBooking(new BookingEditRequestModel { BookingId = idToEdit, PassengerId = newPassId, ScheduleId = newSchedId, TotalAmount = newAmt, Status = newStatus });
                        ShowResult(editRes.IsSuccess, editRes.Message);
                        break;
                    case "4":
                        var idToDelete = ReadInt("Enter Booking ID to Delete: ");
                        var deleteRes = _bookingService.DeleteBooking(new BookingDeleteRequestModel { BookingId = idToDelete });
                        ShowResult(deleteRes.IsSuccess, deleteRes.Message);
                        break;
                    case "5": back = true; break;
                }
            }
        }
        #endregion

        #region Manage Booking Seats
        private static void ManageBookingSeats()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Booking Seat Management ---");
                Console.WriteLine("1. List All");
                Console.WriteLine("2. Create");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");
                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        var list = _bookingSeatService.GetList(new BookingSeatListRequestModel { PageNo = 1, PageSize = 100 });
                        if (list.IsSuccess && list.Data != null)
                        {
                            Console.WriteLine("Seat ID\tBooking ID\tSeat Number");
                            Console.WriteLine("---------------------------------------------");
                            foreach (var s in list.Data)
                            {
                                Console.WriteLine($"{s.SeatId}\t{s.BookingId}\t\t{s.SeatNumber}");
                            }
                        }
                        else ShowResult(false, list.Message);
                        break;
                    case "2":
                        var bookId = ReadInt("Booking ID: ");
                        var seatNo = ReadString("Seat Number: ");
                        var createRes = _bookingSeatService.Create(new BookingSeatCreateRequestModel { BookingId = bookId, SeatNumber = seatNo });
                        ShowResult(createRes.IsSuccess, createRes.Message);
                        break;
                    case "3":
                        var idToEdit = ReadInt("Enter Seat ID to Edit: ");
                        var existing = _bookingSeatService.GetDetail(new BookingSeatDetailRequestModel { SeatId = idToEdit });
                        if (!existing.IsSuccess || existing.Data == null)
                        {
                            ShowResult(false, "Seat not found.");
                            break;
                        }
                        var newBookId = ReadInt($"New Booking ID [{existing.Data.BookingId}]: ", existing.Data.BookingId);
                        var newSeatNo = ReadString($"New Seat Number [{existing.Data.SeatNumber}]: ", required: false);
                        if (string.IsNullOrEmpty(newSeatNo)) newSeatNo = existing.Data.SeatNumber;

                        var editRes = _bookingSeatService.Update(new BookingSeatEditRequestModel { SeatId = idToEdit, BookingId = newBookId, SeatNumber = newSeatNo });
                        ShowResult(editRes.IsSuccess, editRes.Message);
                        break;
                    case "4":
                        var idToDelete = ReadInt("Enter Seat ID to Delete: ");
                        var deleteRes = _bookingSeatService.Delete(new BookingSeatDeleteRequestModel { SeatId = idToDelete });
                        ShowResult(deleteRes.IsSuccess, deleteRes.Message);
                        break;
                    case "5": back = true; break;
                }
            }
        }
        #endregion

        #region Manage Payments
        private static void ManagePayments()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Payment Management ---");
                Console.WriteLine("1. List All");
                Console.WriteLine("2. Create");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");
                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        var list = _paymentService.GetList(new PaymentListRequestModel { PageNo = 1, PageSize = 100 });
                        if (list.IsSuccess && list.Data != null)
                        {
                            Console.WriteLine("ID\tBooking ID\tAmount Paid\tMethod\tTransaction Ref\tPayment Date");
                            Console.WriteLine("-----------------------------------------------------------------------------------");
                            foreach (var p in list.Data)
                            {
                                Console.WriteLine($"{p.PaymentId}\t{p.BookingId}\t\t{p.AmountPaid}\t\t{p.PaymentMethod}\t{p.TransactionRef}\t{p.PaymentDate:yyyy-MM-dd HH:mm}");
                            }
                        }
                        else ShowResult(false, list.Message);
                        break;
                    case "2":
                        var bookId = ReadInt("Booking ID: ");
                        var method = ReadString("Payment Method (optional): ", required: false);
                        var transRef = ReadString("Transaction Ref (optional): ", required: false);
                        var amtPaid = ReadDecimal("Amount Paid: ");
                        var createRes = _paymentService.Create(new PaymentCreateRequestModel
                        {
                            BookingId = bookId,
                            PaymentMethod = string.IsNullOrEmpty(method) ? null : method,
                            TransactionRef = string.IsNullOrEmpty(transRef) ? null : transRef,
                            AmountPaid = amtPaid
                        });
                        ShowResult(createRes.IsSuccess, createRes.Message);
                        break;
                    case "3":
                        var idToEdit = ReadInt("Enter Payment ID to Edit: ");
                        var existing = _paymentService.GetDetail(new PaymentDetailRequestModel { PaymentId = idToEdit });
                        if (!existing.IsSuccess || existing.Data == null)
                        {
                            ShowResult(false, "Payment not found.");
                            break;
                        }
                        var newBookId = ReadInt($"New Booking ID [{existing.Data.BookingId}]: ", existing.Data.BookingId);
                        var newMethod = ReadString($"New Method [{existing.Data.PaymentMethod}]: ", required: false);
                        if (string.IsNullOrEmpty(newMethod)) newMethod = existing.Data.PaymentMethod;
                        var newRef = ReadString($"New Transaction Ref [{existing.Data.TransactionRef}]: ", required: false);
                        if (string.IsNullOrEmpty(newRef)) newRef = existing.Data.TransactionRef;
                        var newAmt = ReadDecimal($"New Amount Paid [{existing.Data.AmountPaid}]: ", existing.Data.AmountPaid);

                        var editRes = _paymentService.Update(new PaymentEditRequestModel
                        {
                            PaymentId = idToEdit,
                            BookingId = newBookId,
                            PaymentMethod = newMethod,
                            TransactionRef = newRef,
                            AmountPaid = newAmt
                        });
                        ShowResult(editRes.IsSuccess, editRes.Message);
                        break;
                    case "4":
                        var idToDelete = ReadInt("Enter Payment ID to Delete: ");
                        var deleteRes = _paymentService.Delete(new PaymentDeleteRequestModel { PaymentId = idToDelete });
                        ShowResult(deleteRes.IsSuccess, deleteRes.Message);
                        break;
                    case "5": back = true; break;
                }
            }
        }
        #endregion
    }
}
