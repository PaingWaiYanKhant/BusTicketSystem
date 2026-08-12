using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using BusTicketSystem.Domain.Features.Route;
using BusTicketSystem.Domain.Features.Bus;
using BusTicketSystem.Domain.Features.BusStation;
using BusTicketSystem.Domain.Features.Schedule;
using BusTicketSystem.Domain.Features.Booking;
using BusTicketSystem.Domain.Features.Payment;
using BusTicketSystem.Domain.Features.BookingSeat;
using BusTicketSystem.Domain.Features.Passenger;

namespace BusTicketSystem.WinFormsApp
{
    public class UserMainForm : MaterialForm
    {
        private readonly IRouteService _routeService;
        private readonly IBusService _busService;
        private readonly IBusStationService _busStationService;
        private readonly IScheduleService _scheduleService;
        private readonly IBookingService _bookingService;
        private readonly IPaymentService _paymentService;
        private readonly IBookingSeatService _bookingSeatService;
        private readonly IPassengerService _passengerService;
        private readonly BusTicketSystem.Domain.Features.Company.ICompanyService _companyService;

        private MaterialTabControl materialTabControl;
        private TabPage tabSearch;
        private TabPage tabHistory;
        private TabPage tabLogout;

        // Search Tab Controls
        private MaterialComboBox cbDeparture;
        private MaterialComboBox cbArrival;
        private MaterialComboBox cbBus;
        private MaterialButton btnFilter;
        private MaterialButton btnResetFilter;
        private FlowLayoutPanel flowLayoutPanelResults;

        // Header controls


        // History Tab Controls
        private MaterialListView lvHistory;
        private MaterialButton btnRefreshHistory;

        public UserMainForm(IRouteService routeService, IBusService busService, IBusStationService busStationService, IScheduleService scheduleService, IBookingService bookingService, IPaymentService paymentService, IBookingSeatService bookingSeatService, IPassengerService passengerService, BusTicketSystem.Domain.Features.Company.ICompanyService companyService)
        {
            _routeService = routeService;
            _busService = busService;
            _busStationService = busStationService;
            _scheduleService = scheduleService;
            _bookingService = bookingService;
            _paymentService = paymentService;
            _bookingSeatService = bookingSeatService;
            _passengerService = passengerService;
            _companyService = companyService;

            InitializeComponent();
            InitializeMaterialSkin();
        }

        private void InitializeMaterialSkin()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Brown500, Primary.Brown700, Primary.Brown100, Accent.DeepOrange200, TextShade.WHITE
            );
            this.FormStyle = FormStyles.ActionBar_48;
        }



        private void InitializeComponent()
        {
            this.materialTabControl = new MaterialTabControl();
            this.tabSearch = new TabPage();
            this.tabHistory = new TabPage();
            this.tabLogout = new TabPage();
            
            // Search controls
            this.cbDeparture = new MaterialComboBox();
            this.cbArrival = new MaterialComboBox();
            this.cbBus = new MaterialComboBox();
            this.btnFilter = new MaterialButton();
            this.btnResetFilter = new MaterialButton();
            this.flowLayoutPanelResults = new FlowLayoutPanel();


            // History controls
            this.lvHistory = new MaterialListView();
            this.btnRefreshHistory = new MaterialButton();

            this.materialTabControl.SuspendLayout();
            this.tabSearch.SuspendLayout();
            this.tabHistory.SuspendLayout();
            this.SuspendLayout();

            // 
            // materialTabControl
            // 
            this.materialTabControl.Controls.Add(this.tabSearch);
            this.materialTabControl.Controls.Add(this.tabHistory);
            this.materialTabControl.Controls.Add(this.tabLogout);
            this.materialTabControl.Depth = 0;
            this.materialTabControl.Dock = DockStyle.Fill;
            this.materialTabControl.Location = new Point(3, 64);
            this.materialTabControl.MouseState = MouseState.HOVER;
            this.materialTabControl.Name = "materialTabControl";
            this.materialTabControl.SelectedIndex = 0;
            this.materialTabControl.Size = new Size(1360, 701);
            this.materialTabControl.SelectedIndexChanged += MaterialTabControl_SelectedIndexChanged;
            
            // 
            // tabSearch
            // 
            this.tabSearch.BackColor = Color.White;
            this.tabSearch.Controls.Add(this.cbDeparture);
            this.tabSearch.Controls.Add(this.cbArrival);
            this.tabSearch.Controls.Add(this.cbBus);
            this.tabSearch.Controls.Add(this.btnFilter);
            this.tabSearch.Controls.Add(this.btnResetFilter);
            this.tabSearch.Controls.Add(this.flowLayoutPanelResults);
            this.tabSearch.Location = new Point(4, 24);
            this.tabSearch.Name = "tabSearch";
            this.tabSearch.Padding = new Padding(3);
            this.tabSearch.Size = new Size(1352, 673);
            this.tabSearch.Text = "Search & Booking";
            
            // cbDeparture
            this.cbDeparture.Hint = "Departure";
            this.cbDeparture.Location = new Point(20, 20);
            this.cbDeparture.Size = new Size(300, 60);
            this.cbDeparture.DropDownHeight = 300;
            this.cbDeparture.IntegralHeight = false;

            // cbArrival
            this.cbArrival.Hint = "Arrival";
            this.cbArrival.Location = new Point(340, 20);
            this.cbArrival.Size = new Size(300, 60);
            this.cbArrival.DropDownHeight = 300;
            this.cbArrival.IntegralHeight = false;

            // cbBus
            this.cbBus.Hint = "Select Bus Company";
            this.cbBus.Location = new Point(660, 20);
            this.cbBus.Size = new Size(300, 60);
            this.cbBus.DropDownHeight = 300;
            this.cbBus.IntegralHeight = false;

            // btnFilter
            this.btnFilter.Text = "FILTER";
            this.btnFilter.Location = new Point(980, 25);
            this.btnFilter.Size = new Size(120, 48);
            this.btnFilter.Click += BtnFilter_Click;

            // btnResetFilter
            this.btnResetFilter.Text = "RESET FILTER";
            this.btnResetFilter.Location = new Point(1120, 25);
            this.btnResetFilter.Size = new Size(150, 48);
            this.btnResetFilter.Click += BtnResetFilter_Click;

            // flowLayoutPanelResults
            this.flowLayoutPanelResults.AutoScroll = true;
            this.flowLayoutPanelResults.Location = new Point(20, 90);
            this.flowLayoutPanelResults.Size = new Size(1300, 560);
            this.flowLayoutPanelResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.flowLayoutPanelResults.Padding = new Padding(10);

            // 
            // tabHistory
            // 
            this.tabHistory.BackColor = Color.White;
            this.tabHistory.Controls.Add(this.btnRefreshHistory);
            this.tabHistory.Controls.Add(this.lvHistory);
            this.tabHistory.Location = new Point(4, 24);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Padding = new Padding(3);
            this.tabHistory.Size = new Size(1352, 673);
            this.tabHistory.Text = "History View";

            // btnRefreshHistory
            this.btnRefreshHistory.Text = "REFRESH";
            this.btnRefreshHistory.Location = new Point(20, 20);
            this.btnRefreshHistory.Size = new Size(150, 48);
            this.btnRefreshHistory.Click += BtnRefreshHistory_Click;

            // lvHistory
            this.lvHistory.AutoSizeTable = false;
            this.lvHistory.BackColor = Color.FromArgb(255, 255, 255);
            this.lvHistory.BorderStyle = BorderStyle.None;
            this.lvHistory.Depth = 0;
            this.lvHistory.FullRowSelect = true;
            this.lvHistory.MinimumSize = new Size(200, 100);
            this.lvHistory.MouseLocation = new Point(-1, -1);
            this.lvHistory.MouseState = MouseState.OUT;
            this.lvHistory.Name = "lvHistory";
            this.lvHistory.OwnerDraw = true;
            this.lvHistory.Size = new Size(1300, 560);
            this.lvHistory.Location = new Point(20, 80);
            this.lvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lvHistory.UseCompatibleStateImageBehavior = false;
            this.lvHistory.View = View.Details;
            this.lvHistory.Font = new Font("Segoe UI", 14F, FontStyle.Regular);
            
            this.lvHistory.Columns.Add("Date", 180);
            this.lvHistory.Columns.Add("Passenger Name", 180);
            this.lvHistory.Columns.Add("Seat No", 120);
            this.lvHistory.Columns.Add("Bus Type", 150);
            this.lvHistory.Columns.Add("Route", 250);
            this.lvHistory.Columns.Add("Total Amount", 150);
            this.lvHistory.Columns.Add("Status", 150);

            // 
            // tabLogout
            // 
            this.tabLogout.Name = "tabLogout";
            this.tabLogout.Text = "Logout";
            
            // 
            // UserMainForm
            // 
            this.ClientSize = new Size(1200, 800);
            this.WindowState = FormWindowState.Maximized;
            this.Name = "UserMainForm";
            this.Text = "Bus Ticket System - Find Tickets";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosed += (s, e) => Application.Exit();
            this.Load += UserMainForm_Load;

            var pnlTabContainer = new Panel { Dock = DockStyle.Fill };
            pnlTabContainer.Padding = new Padding(0, 64, 0, 0); // padding for material form header
            pnlTabContainer.Controls.Add(this.materialTabControl);
            
            this.Controls.Add(pnlTabContainer);
            this.DrawerTabControl = this.materialTabControl;

            this.tabSearch.ResumeLayout(false);
            this.tabHistory.PerformLayout();
            this.materialTabControl.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void MaterialTabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (materialTabControl.SelectedTab != null)
            {
                this.Text = "Bus Ticket System - " + materialTabControl.SelectedTab.Text;
            }
            if (materialTabControl.SelectedTab == tabLogout)
            {
                this.Hide();
                var loginForm = System.Windows.Forms.Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
                if (loginForm != null)
                {
                    loginForm.Show();
                }
                // Reset tab so if it opens again it doesn't instantly logout
                materialTabControl.SelectedIndex = 0;
            }
        }

        private async void UserMainForm_Load(object? sender, EventArgs e)
        {
            await LoadFiltersAsync();
            await LoadHistoryAsync();
        }

        private async void BtnRefreshHistory_Click(object? sender, EventArgs e)
        {
            await LoadHistoryAsync();
        }

        private async System.Threading.Tasks.Task LoadHistoryAsync()
        {
            lvHistory.Items.Clear();
            var bookingsRes = _bookingService.GetBookings(new BusTicketSystem.Domain.Models.Booking.BookingListRequestModel { PageNo = 1, PageSize = 100 });
            var passRes = _passengerService.GetPassengers(new BusTicketSystem.Domain.Models.Passenger.PassengerListRequestModel { PageNo = 1, PageSize = 10000 });
            var schedRes = _scheduleService.GetList(new BusTicketSystem.Domain.Models.Schedule.ScheduleListRequestModel { PageNo = 1, PageSize = 1000 });
            var routeRes = _routeService.GetList(new BusTicketSystem.Domain.Models.Route.RouteListRequestModel { PageNo = 1, PageSize = 1000 });
            var busRes = _busService.GetList(new BusTicketSystem.Domain.Models.Bus.BusListRequestModel { PageNo = 1, PageSize = 1000 });
            var stnRes = _busStationService.GetList(new BusTicketSystem.Domain.Models.BusStation.BusStationListRequestModel { PageNo = 1, PageSize = 1000 });
            var bSeatsRes = _bookingSeatService.GetList(new BusTicketSystem.Domain.Models.BookingSeat.BookingSeatListRequestModel { PageNo = 1, PageSize = 10000 });
            
            if (bookingsRes.IsSuccess && bookingsRes.Data != null)
            {
                foreach (var b in bookingsRes.Data)
                {
                    if (b.PassengerId == 1) // Default hardcoded user ID
                    {
                        string passName = passRes.Data?.FirstOrDefault(p => p.PassengerId == b.PassengerId)?.Name ?? "Unknown";
                        string seatNos = ""; 
                        
                        if (bSeatsRes.IsSuccess && bSeatsRes.Data != null)
                        {
                            seatNos = string.Join(", ", bSeatsRes.Data.Where(bs => bs.BookingId == b.BookingId).Select(bs => bs.SeatNumber));
                        }

                        string busType = "Unknown";
                        string routeName = "Unknown";
                        var sch = schedRes.Data?.FirstOrDefault(s => s.ScheduleId == b.ScheduleId);
                        if (sch != null)
                        {
                            var bus = busRes.Data?.FirstOrDefault(bus => bus.BusId == sch.BusId);
                            if (bus != null) busType = bus.BusType;

                            var route = routeRes.Data?.FirstOrDefault(r => r.RouteId == sch.RouteId);
                            if (route != null)
                            {
                                string dName = stnRes.Data?.FirstOrDefault(s => s.LocationId == route.DepartureLocationId)?.CityName ?? "?";
                                string aName = stnRes.Data?.FirstOrDefault(s => s.LocationId == route.ArrivalLocationId)?.CityName ?? "?";
                                routeName = $"{dName} -> {aName}";
                            }
                        }

                        var item = new ListViewItem(b.BookingDate?.ToString("g") ?? "");
                        item.SubItems.Add(passName);
                        item.SubItems.Add(seatNos);
                        item.SubItems.Add(busType);
                        item.SubItems.Add(routeName);
                        item.SubItems.Add($"${b.TotalAmount}");
                        item.SubItems.Add(b.Status);
                        lvHistory.Items.Add(item);
                    }
                }
            }
        }

        private async System.Threading.Tasks.Task LoadFiltersAsync()
        {
            // Populate combo boxes with data
            var stationsRes = _busStationService.GetList(new BusTicketSystem.Domain.Models.BusStation.BusStationListRequestModel { PageNo = 1, PageSize = 10000 });
            if (stationsRes.IsSuccess && stationsRes.Data != null)
            {
                foreach (var s in stationsRes.Data)
                {
                    string displayText = string.IsNullOrEmpty(s.TerminalName) ? s.CityName : $"{s.TerminalName} ({s.CityName})";
                    cbDeparture.Items.Add(new DropdownItem { Text = displayText, Value = s.LocationId });
                    cbArrival.Items.Add(new DropdownItem { Text = displayText, Value = s.LocationId });
                }
            }
            cbDeparture.SelectedIndex = -1;
            cbArrival.SelectedIndex = -1;

            var companyRes = _companyService.GetList(new BusTicketSystem.Domain.Models.Company.CompanyListRequestModel { PageNo = 1, PageSize = 10000 });
            if (companyRes.IsSuccess && companyRes.Data != null)
            {
                foreach(var c in companyRes.Data)
                {
                    cbBus.Items.Add(new DropdownItem { Text = c.CompanyName, Value = c.OperatorId });
                }
            }
            cbBus.SelectedIndex = -1;
            cbBus.Hint = "Select Company";
        }

        private void BtnResetFilter_Click(object? sender, EventArgs e)
        {
            cbDeparture.SelectedIndex = -1;
            cbArrival.SelectedIndex = -1;
            cbBus.SelectedIndex = -1;
            flowLayoutPanelResults.Controls.Clear();
        }

        private async void BtnFilter_Click(object? sender, EventArgs e)
        {
            flowLayoutPanelResults.Controls.Clear();
            var schedulesRes = _scheduleService.GetList(new BusTicketSystem.Domain.Models.Schedule.ScheduleListRequestModel { PageNo = 1, PageSize = 10000 });
            
            if (schedulesRes.IsSuccess && schedulesRes.Data != null)
            {
                int? selectedDepId = (cbDeparture.SelectedItem as DropdownItem)?.Value;
                int? selectedArrId = (cbArrival.SelectedItem as DropdownItem)?.Value;
                int? selectedCompanyId = (cbBus.SelectedItem as DropdownItem)?.Value;
                string searchedCompanyText = cbBus.Text;

                var routesRes = _routeService.GetList(new BusTicketSystem.Domain.Models.Route.RouteListRequestModel { PageNo = 1, PageSize = 10000 });
                var busesRes = _busService.GetList(new BusTicketSystem.Domain.Models.Bus.BusListRequestModel { PageNo = 1, PageSize = 10000 });
                var stationsRes2 = _busStationService.GetList(new BusTicketSystem.Domain.Models.BusStation.BusStationListRequestModel { PageNo = 1, PageSize = 10000 });
                var companiesRes = _companyService.GetList(new BusTicketSystem.Domain.Models.Company.CompanyListRequestModel { PageNo = 1, PageSize = 10000 });

                foreach (var schedule in schedulesRes.Data)
                {
                    var route = routesRes.Data?.Find(r => r.RouteId == schedule.RouteId);
                    if (route == null) continue;

                    if (selectedDepId.HasValue && route.DepartureLocationId != selectedDepId.Value) continue;
                    if (selectedArrId.HasValue && route.ArrivalLocationId != selectedArrId.Value) continue;
                    
                    var bus = busesRes.Data?.Find(b => b.BusId == schedule.BusId);
                    if (selectedCompanyId.HasValue)
                    {
                        if (bus == null || bus.OperatorId != selectedCompanyId.Value) continue;
                    }
                    else if (!string.IsNullOrEmpty(searchedCompanyText) && searchedCompanyText != "Select Bus Company")
                    {
                        var comp = companiesRes.Data?.FirstOrDefault(c => c.OperatorId == bus?.OperatorId);
                        if (comp == null || !comp.CompanyName.Contains(searchedCompanyText, StringComparison.OrdinalIgnoreCase)) continue;
                    }

                    string depCity = stationsRes2.Data?.FirstOrDefault(s => s.LocationId == route.DepartureLocationId)?.CityName ?? "Unknown";
                    string arrCity = stationsRes2.Data?.FirstOrDefault(s => s.LocationId == route.ArrivalLocationId)?.CityName ?? "Unknown";
                    string busType = bus?.BusType ?? "Unknown";
                    string companyName = companiesRes.Data?.FirstOrDefault(c => c.OperatorId == bus?.OperatorId)?.CompanyName ?? "Unknown";

                    var card = new ScheduleCardControl(schedule, route, depCity, arrCity, busType, companyName);
                    card.BookClicked += Card_BookClicked;
                    flowLayoutPanelResults.Controls.Add(card);
                }
                
                if (flowLayoutPanelResults.Controls.Count == 0)
                {
                    MaterialLabel noResult = new MaterialLabel { Text = "No schedules found for selected filters.", AutoSize = true };
                    flowLayoutPanelResults.Controls.Add(noResult);
                }
            }
        }

        private void Card_BookClicked(object? sender, BusTicketSystem.Domain.Models.Schedule.ScheduleDto e)
        {
            var paymentDialog = new PaymentDialog(_bookingService, _bookingSeatService, _busService, _passengerService, e);
            if (paymentDialog.ShowDialog(this) == DialogResult.OK)
            {
                _ = LoadHistoryAsync(); // Refresh history
            }
        }
    }

    public class DropdownItem
    {
        public string Text { get; set; }
        public int Value { get; set; }
        public override string ToString() { return Text; }
    }
}
