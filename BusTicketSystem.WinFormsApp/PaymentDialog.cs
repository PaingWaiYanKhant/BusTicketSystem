using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using BusTicketSystem.Domain.Models.Booking;
using BusTicketSystem.Domain.Models.Payment;
using BusTicketSystem.Domain.Features.Booking;
using BusTicketSystem.Domain.Features.Payment;
using BusTicketSystem.Domain.Models.Schedule;
using BusTicketSystem.Domain.Features.BookingSeat;
using BusTicketSystem.Domain.Features.Bus;
using BusTicketSystem.Domain.Models.BookingSeat;
using BusTicketSystem.Domain.Features.Passenger;
using BusTicketSystem.Domain.Models.Passenger;

namespace BusTicketSystem.WinFormsApp
{
    public partial class PaymentDialog : MaterialForm
    {
        private readonly IBookingService _bookingService;
        private readonly IBookingSeatService _bookingSeatService;
        private readonly IBusService _busService;
        private readonly IPassengerService _passengerService;
        private readonly ScheduleDto _schedule;

        private MaterialLabel lblInfo;
        private MaterialButton btnUploadImage;
        private PictureBox pbSlip;
        private MaterialButton btnConfirm;
        private MaterialButton btnCancel;
        private FlowLayoutPanel pnlSeats;
        
        private MaterialTextBox2 txtPassengerName;
        private MaterialTextBox2 txtPassengerPhone;
        private MaterialTextBox2 txtPassengerNRC;

        private string _selectedImagePath = string.Empty;
        private List<string> _bookedSeats = new List<string>();
        private List<string> _selectedSeats = new List<string>();

        public PaymentDialog(IBookingService bookingService, IBookingSeatService bookingSeatService, IBusService busService, IPassengerService passengerService, ScheduleDto schedule)
        {
            _bookingService = bookingService;
            _bookingSeatService = bookingSeatService;
            _busService = busService;
            _passengerService = passengerService;
            _schedule = schedule;

            InitializeComponent();
            InitializeMaterialSkin();
            LoadSeatLayout();
        }

        private void InitializeMaterialSkin()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Brown500, Primary.Brown700, Primary.Brown100, Accent.DeepOrange200, TextShade.WHITE
            );
        }

        private void InitializeComponent()
        {
            this.ClientSize = new Size(1150, 750);
            this.Name = "PaymentDialog";
            this.Text = "Select Seat & Payment";
            this.StartPosition = FormStartPosition.CenterParent;

            lblInfo = new MaterialLabel()
            {
                Text = $"Booking for Bus: {_schedule.BusId}, Price per seat: ${_schedule.TicketPrice}",
                Location = new Point(20, 80),
                AutoSize = true
            };

            pnlSeats = new FlowLayoutPanel()
            {
                Location = new Point(20, 110),
                Size = new Size(350, 400),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnUploadImage = new MaterialButton()
            {
                Text = "UPLOAD PAYMENT SLIP",
                Location = new Point(400, 110),
                AutoSize = true
            };
            btnUploadImage.Click += BtnUploadImage_Click;

            pbSlip = new PictureBox()
            {
                Location = new Point(400, 160),
                Size = new Size(350, 350),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            
            txtPassengerName = new MaterialTextBox2() { Hint = "Passenger Name", Location = new Point(780, 110), Size = new Size(300, 48) };
            txtPassengerPhone = new MaterialTextBox2() { Hint = "Phone Number", Location = new Point(780, 180), Size = new Size(300, 48) };
            txtPassengerNRC = new MaterialTextBox2() { Hint = "NRC Number", Location = new Point(780, 250), Size = new Size(300, 48) };

            btnConfirm = new MaterialButton()
            {
                Text = "CONFIRM BOOKING",
                Location = new Point(400, 600),
                AutoSize = true
            };
            btnConfirm.Click += BtnConfirm_Click;

            btnCancel = new MaterialButton()
            {
                Text = "CANCEL",
                Location = new Point(580, 600),
                Type = MaterialButton.MaterialButtonType.Text,
                AutoSize = true
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.Add(lblInfo);
            this.Controls.Add(pnlSeats);
            this.Controls.Add(btnUploadImage);
            this.Controls.Add(pbSlip);
            this.Controls.Add(txtPassengerName);
            this.Controls.Add(txtPassengerPhone);
            this.Controls.Add(txtPassengerNRC);
            this.Controls.Add(btnConfirm);
            this.Controls.Add(btnCancel);
        }

        private void LoadSeatLayout()
        {
            var busRes = _busService.GetDetail(new BusTicketSystem.Domain.Models.Bus.BusDetailRequestModel { BusId = _schedule.BusId });
            if (!busRes.IsSuccess || busRes.Data == null)
            {
                MessageBox.Show("Failed to load bus details.");
                return;
            }

            var bus = busRes.Data;
            int totalSeats = bus.TotalSeats;
            int seatsPerRow = bus.BusType.Contains("VIP", StringComparison.OrdinalIgnoreCase) || bus.BusType.Contains("2+1") ? 3 : 4;

            // Fetch booked seats
            _bookedSeats = GetBookedSeatsForSchedule(_schedule.ScheduleId);

            GenerateGrid(totalSeats, seatsPerRow);
        }

        private List<string> GetBookedSeatsForSchedule(int scheduleId)
        {
            var bookedSeats = new List<string>();
            var bookingsRes = _bookingService.GetBookings(new BookingListRequestModel { PageNo = 1, PageSize = 10000 });
            if (bookingsRes.IsSuccess && bookingsRes.Data != null)
            {
                // We lock seats if booking is Pending or Approved. Only Rejected/Cancelled free up the seat.
                var relevantBookings = bookingsRes.Data.Where(b => b.ScheduleId == scheduleId && (b.Status == "Pending" || b.Status == "Approved"));
                
                var allSeatsRes = _bookingSeatService.GetList(new BusTicketSystem.Domain.Models.BookingSeat.BookingSeatListRequestModel { PageNo = 1, PageSize = 10000 });
                if (allSeatsRes.IsSuccess && allSeatsRes.Data != null)
                {
                    foreach (var booking in relevantBookings)
                    {
                        var seatsForBooking = allSeatsRes.Data.Where(s => s.BookingId == booking.BookingId);
                        bookedSeats.AddRange(seatsForBooking.Select(s => s.SeatNumber));
                    }
                }
            }
            return bookedSeats;
        }

        private void GenerateGrid(int totalSeats, int seatsPerRow)
        {
            pnlSeats.Controls.Clear();
            
            int rows = (int)Math.Ceiling((double)totalSeats / seatsPerRow);
            char rowChar = 'A';

            for (int r = 0; r < rows; r++)
            {
                FlowLayoutPanel rowPanel = new FlowLayoutPanel()
                {
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = false,
                    AutoSize = true,
                    Margin = new Padding(0, 5, 0, 5)
                };

                for (int c = 1; c <= seatsPerRow; c++)
                {
                    int currentSeat = (r * seatsPerRow) + c;
                    if (currentSeat > totalSeats) break;

                    string seatLabel = $"{rowChar}{c}";

                    Button btnSeat = new Button()
                    {
                        Text = seatLabel,
                        Size = new Size(50, 50),
                        Margin = new Padding(5),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.Green,
                        ForeColor = Color.White,
                        Tag = seatLabel
                    };

                    if (_bookedSeats.Contains(seatLabel))
                    {
                        btnSeat.BackColor = Color.Gray;
                        btnSeat.Enabled = false;
                    }
                    else
                    {
                        btnSeat.Click += BtnSeat_Click;
                    }

                    rowPanel.Controls.Add(btnSeat);

                    // Add aisle space
                    if ((seatsPerRow == 4 && c == 2) || (seatsPerRow == 3 && c == 2))
                    {
                        Panel aisle = new Panel() { Size = new Size(30, 50), BackColor = Color.Transparent };
                        rowPanel.Controls.Add(aisle);
                    }
                }
                
                pnlSeats.Controls.Add(rowPanel);
                rowChar++;
            }
        }

        private void BtnSeat_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                string seat = btn.Tag.ToString();
                if (_selectedSeats.Contains(seat))
                {
                    _selectedSeats.Remove(seat);
                    btn.BackColor = Color.Green;
                }
                else
                {
                    _selectedSeats.Add(seat);
                    btn.BackColor = Color.Red;
                }

                UpdateInfoLabel();
            }
        }

        private void UpdateInfoLabel()
        {
            lblInfo.Text = $"Booking for Bus: {_schedule.BusId} | Seats selected: {_selectedSeats.Count} | Total: ${_selectedSeats.Count * _schedule.TicketPrice}";
        }

        private void BtnUploadImage_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _selectedImagePath = ofd.FileName;
                    pbSlip.ImageLocation = _selectedImagePath;
                }
            }
        }

        private void BtnConfirm_Click(object? sender, EventArgs e)
        {
            if (_selectedSeats.Count == 0)
            {
                MessageBox.Show("Please select at least one seat.");
                return;
            }

            if (string.IsNullOrEmpty(_selectedImagePath))
            {
                MessageBox.Show("Please upload a payment slip.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassengerName.Text) || string.IsNullOrWhiteSpace(txtPassengerPhone.Text))
            {
                MessageBox.Show("Please fill in the passenger name and phone number.");
                return;
            }

            try
            {
                // Create Passenger
                var passReq = new PassengerCreateRequestModel { Name = txtPassengerName.Text, Phone = txtPassengerPhone.Text, Nrcnumber = txtPassengerNRC.Text ?? "" };
                _passengerService.CreatePassenger(passReq);

                // Find the passenger we just created
                var passRes = _passengerService.GetPassengers(new PassengerListRequestModel { PageNo = 1, PageSize = 10000 });
                var passenger = passRes.Data?.FindLast(p => p.Phone == passReq.Phone);
                if (passenger == null)
                {
                    MessageBox.Show("Error: Could not retrieve created passenger.");
                    return;
                }

                // Save image to local folder
                string appDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PaymentSlips");
                if (!Directory.Exists(appDataPath))
                {
                    Directory.CreateDirectory(appDataPath);
                }
                
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(_selectedImagePath);
                string destinationPath = Path.Combine(appDataPath, fileName);
                File.Copy(_selectedImagePath, destinationPath);

                // Create Booking
                var bookingReq = new BookingCreateRequestModel
                {
                    ScheduleId = _schedule.ScheduleId,
                    PassengerId = passenger.PassengerId,
                    TotalAmount = _schedule.TicketPrice * _selectedSeats.Count,
                    Status = "Pending",
                    PaymentSlipPath = destinationPath
                };
                
                var createdBooking = _bookingService.CreateBooking(bookingReq);
                if (!createdBooking.IsSuccess)
                {
                    MessageBox.Show("Error creating booking: " + createdBooking.Message);
                    return;
                }

                // Since we don't get the BookingId back from CreateBooking request model directly, 
                // we fetch the latest booking for this passenger.
                var allBookings = _bookingService.GetBookings(new BookingListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
                var myLatestBooking = allBookings?.FindLast(b => b.PassengerId == passenger.PassengerId && b.ScheduleId == _schedule.ScheduleId);

                if (myLatestBooking != null)
                {
                    // Create BookingSeats
                    foreach (var seat in _selectedSeats)
                    {
                        _bookingSeatService.Create(new BookingSeatCreateRequestModel
                        {
                            BookingId = myLatestBooking.BookingId,
                            SeatNumber = seat
                        });
                    }
                }

                MessageBox.Show("Booking confirmed successfully and is awaiting approval!");
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing booking: " + ex.Message);
            }
        }
    }
}
