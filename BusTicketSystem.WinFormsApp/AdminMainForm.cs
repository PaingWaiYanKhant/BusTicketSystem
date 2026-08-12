using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using BusTicketSystem.Domain.Features.Booking;
using BusTicketSystem.Domain.Features.Company;
using BusTicketSystem.Domain.Features.Bus;
using BusTicketSystem.Domain.Features.BusStation;
using BusTicketSystem.Domain.Features.Route;
using BusTicketSystem.Domain.Features.Schedule;
using BusTicketSystem.Domain.Features.Passenger;
using BusTicketSystem.Domain.Models.Booking;
using System.Collections.Generic;

namespace BusTicketSystem.WinFormsApp
{
    public class AdminMainForm : MaterialForm
    {
        private readonly IBookingService _bookingService;
        private readonly ICompanyService _companyService;
        private readonly IBusService _busService;
        private readonly IBusStationService _busStationService;
        private readonly IRouteService _routeService;
        private readonly IScheduleService _scheduleService;
        private readonly IPassengerService _passengerService;

        private MaterialTabControl tabControl;
        private TabPage tabLogout;
        
        // Dashboard Tab
        private DataGridView dgvPendingBookings;
        private Label lblTotalBuses;
        private Label lblTotalCompanies;
        private Label lblBookingsToday;
        private Label lblTotalBookings;

        public AdminMainForm(
            IBookingService bookingService, 
            ICompanyService companyService,
            IBusService busService,
            IBusStationService busStationService,
            IRouteService routeService,
            IScheduleService scheduleService,
            IPassengerService passengerService)
        {
            _bookingService = bookingService;
            _companyService = companyService;
            _busService = busService;
            _busStationService = busStationService;
            _routeService = routeService;
            _scheduleService = scheduleService;
            _passengerService = passengerService;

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



        private DataGridView CreateMaterialGrid()
        {
            var dgv = new DataGridView();
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowTemplate.Height = 50;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            
            // Material Palette Styling
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(121, 85, 72); // Brown500
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 50;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.White;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            dgv.CellPainting += Dgv_CellPainting;

            return dgv;
        }

        private void Dgv_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var grid = sender as DataGridView;
                if (grid != null && grid.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
                {
                    e.PaintBackground(e.CellBounds, true);
                    
                    var rect = e.CellBounds;
                    rect.Inflate(-2, -2); // padding for the chip
                    
                    var btnStyle = grid.Columns[e.ColumnIndex].DefaultCellStyle;
                    var backColor = btnStyle.BackColor != Color.Empty ? btnStyle.BackColor : Color.FromArgb(33, 150, 243);
                    var foreColor = Color.Black; // Force black text
                    
                    using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
                    {
                        int radius = 15;
                        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
                        path.CloseFigure();
                        
                        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        using (Brush brush = new SolidBrush(backColor))
                        {
                            e.Graphics.FillPath(brush, path);
                        }
                        
                        string text = (e.FormattedValue as string) ?? grid.Columns[e.ColumnIndex].HeaderText;
                        if (string.IsNullOrEmpty(text) && grid.Columns[e.ColumnIndex] is DataGridViewButtonColumn btnCol) text = btnCol.Text;

                        using (Font boldFont = new Font(e.CellStyle.Font, FontStyle.Bold))
                        {
                            TextRenderer.DrawText(e.Graphics, text, boldFont, rect, foreColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                        }
                    }
                    e.Handled = true;
                }
            }
        }

        private void InitializeComponent()
        {
            this.ClientSize = new Size(1200, 800);
            this.WindowState = FormWindowState.Maximized;
            this.Name = "AdminMainForm";
            this.Text = "Bus Ticket System - Admin Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosed += (s, e) => Application.Exit();
            this.Load += AdminMainForm_Load;

            tabControl = new MaterialTabControl()
            {
                Dock = DockStyle.Fill
            };
            
            var pnlTabContainer = new Panel { Dock = DockStyle.Fill };
            pnlTabContainer.Padding = new Padding(0, 64, 0, 0); // padding for material form header
            pnlTabContainer.Controls.Add(tabControl);
            this.Controls.Add(pnlTabContainer);
            this.DrawerTabControl = tabControl;

            BuildDashboardTab();
            BuildManageTab("Companies", LoadCompanies, AddCompany, EditCompany, DeleteCompany, 
                new[] { "ID", "Company Name", "Contact" }, 1);
            BuildManageTab("Buses", LoadBuses, AddBus, EditBus, DeleteBus, 
                new[] { "ID", "Operator", "Bus Name", "Type", "Plate", "Seats" }, 2);
            BuildManageTab("Stations", LoadStations, AddStation, EditStation, DeleteStation, 
                new[] { "ID", "City Name", "Terminal" }, 1);
            BuildManageTab("Routes", LoadRoutes, AddRoute, EditRoute, DeleteRoute, 
                new[] { "ID", "Departure", "Arrival", "Distance (km)" }, 1);
            BuildManageTab("Schedules", LoadSchedules, AddSchedule, EditSchedule, DeleteSchedule, 
                new[] { "ID", "Route", "Bus", "Dep Time", "Arr Time", "Price" }, 1);
            BuildManageTab("Bookings", LoadAllBookings, null, null, null, 
                new[] { "Booking ID", "Passenger", "Route", "Date", "Total", "Status" }, 2);

            tabLogout = new TabPage("Logout");
            tabControl.TabPages.Add(tabLogout);
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
        }

        private void TabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabControl.SelectedTab != null)
            {
                this.Text = "Bus Ticket System - " + tabControl.SelectedTab.Text;
            }
            if (tabControl.SelectedTab == tabLogout)
            {
                this.Hide();
                var loginForm = System.Windows.Forms.Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
                if (loginForm != null) loginForm.Show();
                tabControl.SelectedIndex = 0; // reset
            }
        }

        private void BuildDashboardTab()
        {
            TabPage tab = new TabPage("Dashboard");
            tab.BackColor = Color.White;
            
            var pnlSummary = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 220, Padding = new Padding(10), AutoScroll = true, WrapContents = false };
            var pnlGridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            
            lblTotalBuses = new Label();
            lblTotalCompanies = new Label();
            lblBookingsToday = new Label();
            lblTotalBookings = new Label();

            pnlSummary.Controls.Add(CreateSummaryCard("Total Buses", lblTotalBuses, Color.FromArgb(33, 150, 243)));
            pnlSummary.Controls.Add(CreateSummaryCard("Total Companies", lblTotalCompanies, Color.FromArgb(76, 175, 80)));
            pnlSummary.Controls.Add(CreateSummaryCard("Today's Bookings", lblBookingsToday, Color.FromArgb(255, 152, 0)));
            pnlSummary.Controls.Add(CreateSummaryCard("Total Bookings", lblTotalBookings, Color.FromArgb(156, 39, 176)));

            var pnlRefresh = new Panel { Dock = DockStyle.Top, Height = 50 };
            var btnRefresh = new MaterialButton() { Text = "REFRESH", Location = new Point(0, 10), AutoSize = true };
            btnRefresh.Click += async (s, e) => await LoadPendingBookingsAsync();
            pnlRefresh.Controls.Add(btnRefresh);

            dgvPendingBookings = CreateMaterialGrid();
            dgvPendingBookings.Dock = DockStyle.Fill;
            dgvPendingBookings.RowTemplate.Height = 60;
            dgvPendingBookings.Columns.Add("BookingID", "Booking ID");
            dgvPendingBookings.Columns.Add("Passenger", "Passenger");
            dgvPendingBookings.Columns.Add("Date", "Date");
            dgvPendingBookings.Columns.Add("Total", "Total");
            dgvPendingBookings.Columns.Add("Status", "Status");

            var colSlip = new DataGridViewImageColumn { Name = "Slip", HeaderText = "Slip", ImageLayout = DataGridViewImageCellLayout.Zoom, Width = 80 };
            dgvPendingBookings.Columns.Add(colSlip);

            var colApprove = new DataGridViewButtonColumn { Name = "Approve", HeaderText = "", Text = "Approve", UseColumnTextForButtonValue = true, Width = 100 };
            colApprove.DefaultCellStyle.BackColor = Color.FromArgb(200, 255, 200); // Light Green
            colApprove.DefaultCellStyle.Padding = new Padding(10, 10, 10, 10);
            colApprove.FlatStyle = FlatStyle.Flat;
            dgvPendingBookings.Columns.Add(colApprove);

            var colReject = new DataGridViewButtonColumn { Name = "Reject", HeaderText = "", Text = "Reject", UseColumnTextForButtonValue = true, Width = 100 };
            colReject.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200); // Light Red
            colReject.DefaultCellStyle.Padding = new Padding(10, 10, 10, 10);
            colReject.FlatStyle = FlatStyle.Flat;
            dgvPendingBookings.Columns.Add(colReject);

            dgvPendingBookings.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvPendingBookings.CellContentClick += DgvPendingBookings_CellContentClick;

            pnlGridContainer.Controls.Add(dgvPendingBookings);
            pnlGridContainer.Controls.Add(pnlRefresh);

            tab.Controls.Add(pnlGridContainer);
            tab.Controls.Add(pnlSummary);
            
            tabControl.TabPages.Add(tab);
        }

        private Panel CreateSummaryCard(string title, Label valueLabel, Color bgColor)
        {
            var card = new Panel { Width = 200, Height = 200, BackColor = bgColor, Margin = new Padding(10) };
            var lblTitle = new Label { Text = title, ForeColor = Color.White, Font = new Font("Segoe UI", 16F, FontStyle.Bold), Location = new Point(10, 20), AutoSize = true, MaximumSize = new Size(180, 0) };
            valueLabel.ForeColor = Color.White;
            valueLabel.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            valueLabel.Location = new Point(10, 80);
            valueLabel.AutoSize = true;
            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);
            return card;
        }

        private async void DgvPendingBookings_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var b = dgvPendingBookings.Rows[e.RowIndex].Tag as BookingDto;
            if (b == null) return;

            string colName = dgvPendingBookings.Columns[e.ColumnIndex].Name;

            if (colName == "Approve")
            {
                _bookingService.UpdateBooking(new BusTicketSystem.Domain.Models.Booking.BookingEditRequestModel { BookingId = b.BookingId, Status = "Approved" });
                await LoadPendingBookingsAsync();
            }
            else if (colName == "Reject")
            {
                _bookingService.UpdateBooking(new BusTicketSystem.Domain.Models.Booking.BookingEditRequestModel { BookingId = b.BookingId, Status = "Rejected" });
                await LoadPendingBookingsAsync();
            }
            else if (colName == "Slip")
            {
                if (!string.IsNullOrEmpty(b.PaymentSlipPath))
                {
                    try {
                        var popup = new Form { StartPosition = FormStartPosition.CenterParent, Size = new Size(600, 800), Text = "Payment Slip" };
                        var pb = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
                        pb.Load(b.PaymentSlipPath); // Automatically handles local paths and HTTP URLs
                        popup.Controls.Add(pb);
                        popup.ShowDialog();
                    } catch (Exception ex) {
                        MessageBox.Show("Could not load image: " + ex.Message, "Error");
                    }
                }
            }
        }

        private void BuildManageTab(string title, Action<DataGridView, int> loadAction, EventHandler? addAction, EventHandler? editAction, EventHandler? deleteAction, string[] columns, int fillColumnIndex)
        {
            TabPage tab = new TabPage(title);
            tab.BackColor = Color.White;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.White };
            var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20, 10, 20, 10) };

            DataGridView dgv = CreateMaterialGrid();
            dgv.Dock = DockStyle.Fill;
            foreach (var col in columns) dgv.Columns.Add(col, col);
            
            if (columns.Length > fillColumnIndex)
            {
                dgv.Columns[fillColumnIndex].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            if (editAction != null)
            {
                var editCol = new DataGridViewButtonColumn { Name = "Edit", HeaderText = "", Text = "Edit", UseColumnTextForButtonValue = true };
                editCol.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 128); // Pale Orange
                editCol.DefaultCellStyle.ForeColor = Color.Black;
                editCol.DefaultCellStyle.Padding = new Padding(10, 10, 10, 10);
                editCol.Width = 120;
                editCol.MinimumWidth = 120;
                editCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                editCol.FlatStyle = FlatStyle.Flat;
                dgv.Columns.Add(editCol);
            }
            if (deleteAction != null)
            {
                var delCol = new DataGridViewButtonColumn { Name = "Delete", HeaderText = "", Text = "Delete", UseColumnTextForButtonValue = true };
                delCol.DefaultCellStyle.BackColor = Color.FromArgb(255, 128, 128); // Pale Red
                delCol.DefaultCellStyle.ForeColor = Color.Black;
                delCol.DefaultCellStyle.Padding = new Padding(10, 10, 10, 10);
                delCol.Width = 120;
                delCol.MinimumWidth = 120;
                delCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                delCol.FlatStyle = FlatStyle.Flat;
                dgv.Columns.Add(delCol);
            }

            // Hide ID column if exists
            if (columns.Length > 0 && (columns[0] == "ID" || columns[0] == "Booking ID"))
            {
                dgv.Columns[0].Visible = false;
            }

            // Prevent column sorting and header click visual style
            foreach (DataGridViewColumn c in dgv.Columns)
            {
                c.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            pnlGrid.Controls.Add(dgv);

            int currentPage = 1;

            var btnRefresh = new MaterialButton() { Text = "REFRESH", Location = new Point(20, 15) };
            btnRefresh.Click += (s, e) => loadAction(dgv, currentPage);
            pnlTop.Controls.Add(btnRefresh);

            if (addAction != null)
            {
                var btnAdd = new MaterialButton() { Text = "ADD", Location = new Point(150, 15) };
                btnAdd.Click += (s, e) => { addAction.DynamicInvoke(s, e); loadAction(dgv, currentPage); };
                pnlTop.Controls.Add(btnAdd);
            }

            var btnPrev = new MaterialButton() { Text = "PREV", Location = new Point(20, 15), Type = MaterialButton.MaterialButtonType.Outlined };
            var lblPage = new MaterialLabel() { Text = "Page 1", Location = new Point(110, 20), AutoSize = true };
            var btnNext = new MaterialButton() { Text = "NEXT", Location = new Point(190, 15), Type = MaterialButton.MaterialButtonType.Outlined };

            btnPrev.Click += (s, e) => { if (currentPage > 1) { currentPage--; lblPage.Text = $"Page {currentPage}"; loadAction(dgv, currentPage); } };
            btnNext.Click += (s, e) => { currentPage++; lblPage.Text = $"Page {currentPage}"; loadAction(dgv, currentPage); };

            pnlBottom.Controls.Add(btnPrev);
            pnlBottom.Controls.Add(lblPage);
            pnlBottom.Controls.Add(btnNext);
            
            dgv.CellContentClick += (s, e) => 
            {
                var grid = (DataGridView)s;
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    string colName = grid.Columns[e.ColumnIndex].Name;
                    if (colName == "Edit" && editAction != null)
                    {
                        editAction.DynamicInvoke(grid.Rows[e.RowIndex].Tag, e);
                        loadAction(dgv, currentPage);
                    }
                    else if (colName == "Delete" && deleteAction != null)
                    {
                        deleteAction.DynamicInvoke(grid.Rows[e.RowIndex].Tag, e);
                        loadAction(dgv, currentPage);
                    }
                }
            };

            // Order of adding determines docking sequence
            tab.Controls.Add(pnlGrid);
            tab.Controls.Add(pnlTop);
            tab.Controls.Add(pnlBottom);
            
            tabControl.SelectedIndexChanged += (s, e) => {
                if (tabControl.SelectedTab == tab && dgv.Rows.Count == 0) loadAction(dgv, currentPage);
            };
            
            // Reload if window gets resized to recalculate page size automatically
            dgv.Resize += (s, e) => 
            {
                if (tabControl.SelectedTab == tab)
                    loadAction(dgv, currentPage);
            };

            tabControl.TabPages.Add(tab);
        }

        private int GetDynamicPageSize(DataGridView dgv)
        {
            if (dgv.ClientSize.Height == 0) return 10;
            int availableHeight = dgv.ClientSize.Height - dgv.ColumnHeadersHeight;
            int rows = availableHeight / dgv.RowTemplate.Height;
            return rows > 0 ? rows : 5;
        }

        private async void AdminMainForm_Load(object? sender, EventArgs e)
        {
            await LoadPendingBookingsAsync();
        }

        // --- DASHBOARD METHODS ---
        private async System.Threading.Tasks.Task LoadPendingBookingsAsync()
        {
            dgvPendingBookings.Rows.Clear();
            var bookingsRes = _bookingService.GetBookings(new BookingListRequestModel { PageNo = 1, PageSize = 100 });
            var passRes = _passengerService.GetPassengers(new BusTicketSystem.Domain.Models.Passenger.PassengerListRequestModel { PageNo = 1, PageSize = 10000 });
            
            var allBuses = _busService.GetList(new BusTicketSystem.Domain.Models.Bus.BusListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var allCompanies = _companyService.GetList(new BusTicketSystem.Domain.Models.Company.CompanyListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var allBookings = bookingsRes.Data;

            if (lblTotalBuses != null) lblTotalBuses.Text = $"{allBuses?.Count ?? 0}";
            if (lblTotalCompanies != null) lblTotalCompanies.Text = $"{allCompanies?.Count ?? 0}";
            if (lblTotalBookings != null) lblTotalBookings.Text = $"{allBookings?.Count ?? 0}";
            if (lblBookingsToday != null) lblBookingsToday.Text = $"{allBookings?.Count(b => b.BookingDate.HasValue && b.BookingDate.Value.Date == DateTime.Today) ?? 0}";
            
            if (bookingsRes.IsSuccess && bookingsRes.Data != null)
            {
                foreach (var b in bookingsRes.Data.Where(b => b.Status == "Pending"))
                {
                    var pass = passRes.Data?.FirstOrDefault(p => p.PassengerId == b.PassengerId);
                    
                    Image slipImg = null;
                    if (!string.IsNullOrEmpty(b.PaymentSlipPath))
                    {
                        try {
                            // Instead of loading it completely (which can lock or be slow), we could use a placeholder or thumbnail.
                            // But for simplicity, we'll try to load a thumbnail if it's a local file.
                            if (File.Exists(b.PaymentSlipPath))
                            {
                                using (var ms = new MemoryStream(File.ReadAllBytes(b.PaymentSlipPath)))
                                {
                                    var img = Image.FromStream(ms);
                                    slipImg = new Bitmap(img, new Size(100, 100));
                                }
                            }
                        } catch { } // Ignore thumbnail errors
                    }

                    int index = dgvPendingBookings.Rows.Add(b.BookingId.ToString(), pass?.Name ?? "Unknown", b.BookingDate?.ToString("g") ?? "", $"${b.TotalAmount}", b.Status, slipImg);
                    dgvPendingBookings.Rows[index].Tag = b;
                }
            }
        }


        // --- MANAGE COMPANIES ---
        private void LoadCompanies(DataGridView dgv, int pageNo)
        {
            dgv.Rows.Clear();
            var res = _companyService.GetList(new BusTicketSystem.Domain.Models.Company.CompanyListRequestModel { PageNo = pageNo, PageSize = GetDynamicPageSize(dgv) });
            if (res.IsSuccess && res.Data != null)
            {
                foreach (var item in res.Data)
                {
                    int idx = dgv.Rows.Add(item.OperatorId.ToString(), item.CompanyName, item.ContactPhone);
                    dgv.Rows[idx].Tag = item;
                }
            }
        }
        private void AddCompany(object? s, EventArgs e)
        {
            var req = new BusTicketSystem.Domain.Models.Company.CompanyCreateRequestModel();
            var dlg = new GenericEditDialog(req, "Add Company", new[] { "OperatorId" });
            if (dlg.ShowDialog() == DialogResult.OK) { _companyService.Create(req); }
        }
        private void EditCompany(object? s, EventArgs e)
        {
            if (s == null) return;
            var obj = (BusTicketSystem.Domain.Models.Company.CompanyDto)s;
            var req = new BusTicketSystem.Domain.Models.Company.CompanyEditRequestModel 
            { 
                OperatorId = obj.OperatorId, CompanyName = obj.CompanyName, ContactPhone = obj.ContactPhone 
            };
            var dlg = new GenericEditDialog(req, "Edit Company", new[] { "OperatorId" });
            if (dlg.ShowDialog() == DialogResult.OK) { _companyService.Update(req); }
        }
        private void DeleteCompany(object? s, EventArgs e)
        {
            if (s == null) return;
            var obj = (BusTicketSystem.Domain.Models.Company.CompanyDto)s;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                _companyService.Delete(new BusTicketSystem.Domain.Models.Company.CompanyDeleteRequestModel { OperatorId = obj.OperatorId });
        }

        // --- MANAGE BUSES ---
        private void LoadBuses(DataGridView dgv, int pageNo)
        {
            dgv.Rows.Clear();
            var res = _busService.GetList(new BusTicketSystem.Domain.Models.Bus.BusListRequestModel { PageNo = pageNo, PageSize = GetDynamicPageSize(dgv) });
            var ops = _companyService.GetList(new BusTicketSystem.Domain.Models.Company.CompanyListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            
            if (res.IsSuccess && res.Data != null)
            {
                foreach (var item in res.Data)
                {
                    string opName = ops?.FirstOrDefault(x => x.OperatorId == item.OperatorId)?.CompanyName ?? "Unknown";
                    int idx = dgv.Rows.Add(item.BusId.ToString(), opName, item.BusName, item.BusType, item.PlateNumber, item.TotalSeats.ToString());
                    dgv.Rows[idx].Tag = item;
                }
            }
        }
        private void AddBus(object? s, EventArgs e)
        {
            var ops = _companyService.GetList(new BusTicketSystem.Domain.Models.Company.CompanyListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var lookups = new Dictionary<string, List<DropdownItem>>();
            if (ops != null)
                lookups["OperatorId"] = ops.Select(x => new DropdownItem { Text = x.CompanyName, Value = x.OperatorId }).ToList();

            var req = new BusTicketSystem.Domain.Models.Bus.BusCreateRequestModel();
            var dlg = new GenericEditDialog(req, "Add Bus", new[] { "BusId" }, lookups);
            if (dlg.ShowDialog() == DialogResult.OK) { _busService.Create(req); }
        }
        private void EditBus(object? s, EventArgs e)
        {
            if (s == null) return;
            var obj = (BusTicketSystem.Domain.Models.Bus.BusDto)s;
            var req = new BusTicketSystem.Domain.Models.Bus.BusEditRequestModel { BusId = obj.BusId, OperatorId = obj.OperatorId, BusName = obj.BusName, BusType = obj.BusType, PlateNumber = obj.PlateNumber, TotalSeats = obj.TotalSeats };
            
            var ops = _companyService.GetList(new BusTicketSystem.Domain.Models.Company.CompanyListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var lookups = new Dictionary<string, List<DropdownItem>>();
            if (ops != null)
                lookups["OperatorId"] = ops.Select(x => new DropdownItem { Text = x.CompanyName, Value = x.OperatorId }).ToList();

            var dlg = new GenericEditDialog(req, "Edit Bus", new[] { "BusId" }, lookups);
            if (dlg.ShowDialog() == DialogResult.OK) { _busService.Update(req); }
        }
        private void DeleteBus(object? s, EventArgs e)
        {
            if (s == null) return;
            var obj = (BusTicketSystem.Domain.Models.Bus.BusDto)s;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                _busService.Delete(new BusTicketSystem.Domain.Models.Bus.BusDeleteRequestModel { BusId = obj.BusId });
        }

        // --- MANAGE STATIONS ---
        private void LoadStations(DataGridView dgv, int pageNo)
        {
            dgv.Rows.Clear();
            var res = _busStationService.GetList(new BusTicketSystem.Domain.Models.BusStation.BusStationListRequestModel { PageNo = pageNo, PageSize = GetDynamicPageSize(dgv) });
            if (res.IsSuccess && res.Data != null)
            {
                foreach (var item in res.Data)
                {
                    int idx = dgv.Rows.Add(item.LocationId.ToString(), item.CityName, item.TerminalName ?? "");
                    dgv.Rows[idx].Tag = item;
                }
            }
        }
        private void AddStation(object? s, EventArgs e)
        {
            var req = new BusTicketSystem.Domain.Models.BusStation.BusStationCreateRequestModel();
            var dlg = new GenericEditDialog(req, "Add Station", new[] { "LocationId" });
            if (dlg.ShowDialog() == DialogResult.OK) { _busStationService.Create(req); }
        }
        private void EditStation(object? s, EventArgs e)
        {
            if (s == null) return;
            var obj = (BusTicketSystem.Domain.Models.BusStation.BusStationDto)s;
            var req = new BusTicketSystem.Domain.Models.BusStation.BusStationEditRequestModel { LocationId = obj.LocationId, CityName = obj.CityName, TerminalName = obj.TerminalName };
            var dlg = new GenericEditDialog(req, "Edit Station", new[] { "LocationId" });
            if (dlg.ShowDialog() == DialogResult.OK) { _busStationService.Update(req); }
        }
        private void DeleteStation(object? s, EventArgs e)
        {
            if (s == null) return;
            var obj = (BusTicketSystem.Domain.Models.BusStation.BusStationDto)s;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                _busStationService.Delete(new BusTicketSystem.Domain.Models.BusStation.BusStationDeleteRequestModel { LocationId = obj.LocationId });
        }

        // --- MANAGE ROUTES ---
        private void LoadRoutes(DataGridView dgv, int pageNo)
        {
            dgv.Rows.Clear();
            var res = _routeService.GetList(new BusTicketSystem.Domain.Models.Route.RouteListRequestModel { PageNo = pageNo, PageSize = GetDynamicPageSize(dgv) });
            var stns = _busStationService.GetList(new BusTicketSystem.Domain.Models.BusStation.BusStationListRequestModel { PageNo = 1, PageSize = 1000 }).Data;

            if (res.IsSuccess && res.Data != null)
            {
                foreach (var item in res.Data)
                {
                    string depName = stns?.FirstOrDefault(x => x.LocationId == item.DepartureLocationId)?.CityName ?? "Unknown";
                    string arrName = stns?.FirstOrDefault(x => x.LocationId == item.ArrivalLocationId)?.CityName ?? "Unknown";

                    int idx = dgv.Rows.Add(item.RouteId.ToString(), depName, arrName, item.DistanceKm?.ToString() ?? "");
                    dgv.Rows[idx].Tag = item;
                }
            }
        }
        private void AddRoute(object? s, EventArgs e)
        {
            var stns = _busStationService.GetList(new BusTicketSystem.Domain.Models.BusStation.BusStationListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var lookups = new Dictionary<string, List<DropdownItem>>();
            if (stns != null)
            {
                var stnList = stns.Select(x => new DropdownItem { Text = x.CityName, Value = x.LocationId }).ToList();
                lookups["DepartureLocationId"] = stnList;
                lookups["ArrivalLocationId"] = stnList;
            }

            var req = new BusTicketSystem.Domain.Models.Route.RouteCreateRequestModel();
            var dlg = new GenericEditDialog(req, "Add Route", new[] { "RouteId" }, lookups);
            if (dlg.ShowDialog() == DialogResult.OK) { _routeService.Create(req); }
        }
        private void EditRoute(object? s, EventArgs e)
        {
            if (s == null) return;
            var obj = (BusTicketSystem.Domain.Models.Route.RouteDto)s;
            var req = new BusTicketSystem.Domain.Models.Route.RouteEditRequestModel { RouteId = obj.RouteId, DepartureLocationId = obj.DepartureLocationId, ArrivalLocationId = obj.ArrivalLocationId, DistanceKm = obj.DistanceKm };
            
            var stns = _busStationService.GetList(new BusTicketSystem.Domain.Models.BusStation.BusStationListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var lookups = new Dictionary<string, List<DropdownItem>>();
            if (stns != null)
            {
                var stnList = stns.Select(x => new DropdownItem { Text = x.CityName, Value = x.LocationId }).ToList();
                lookups["DepartureLocationId"] = stnList;
                lookups["ArrivalLocationId"] = stnList;
            }

            var dlg = new GenericEditDialog(req, "Edit Route", new[] { "RouteId" }, lookups);
            if (dlg.ShowDialog() == DialogResult.OK) { _routeService.Update(req); }
        }
        private void DeleteRoute(object? s, EventArgs e)
        {
            if (s == null) return;
            var obj = (BusTicketSystem.Domain.Models.Route.RouteDto)s;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                _routeService.Delete(new BusTicketSystem.Domain.Models.Route.RouteDeleteRequestModel { RouteId = obj.RouteId });
        }

        // --- MANAGE SCHEDULES ---
        private void LoadSchedules(DataGridView dgv, int pageNo)
        {
            dgv.Rows.Clear();
            var res = _scheduleService.GetList(new BusTicketSystem.Domain.Models.Schedule.ScheduleListRequestModel { PageNo = pageNo, PageSize = GetDynamicPageSize(dgv) });
            var routes = _routeService.GetList(new BusTicketSystem.Domain.Models.Route.RouteListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var buses = _busService.GetList(new BusTicketSystem.Domain.Models.Bus.BusListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var stations = _busStationService.GetList(new BusTicketSystem.Domain.Models.BusStation.BusStationListRequestModel { PageNo = 1, PageSize = 1000 }).Data;

            if (res.IsSuccess && res.Data != null)
            {
                foreach (var item in res.Data)
                {
                    string busName = buses?.FirstOrDefault(x => x.BusId == item.BusId)?.BusName ?? "Unknown Bus";
                    
                    var route = routes?.FirstOrDefault(x => x.RouteId == item.RouteId);
                    string routeName = "Unknown Route";
                    if (route != null)
                    {
                        string dName = stations?.FirstOrDefault(s => s.LocationId == route.DepartureLocationId)?.CityName ?? "?";
                        string aName = stations?.FirstOrDefault(s => s.LocationId == route.ArrivalLocationId)?.CityName ?? "?";
                        routeName = $"{dName} -> {aName}";
                    }

                    int idx = dgv.Rows.Add(item.ScheduleId.ToString(), routeName, busName, item.DepartureDateTime.ToString("g"), item.ArrivalDateTime.ToString("g"), item.TicketPrice.ToString());
                    dgv.Rows[idx].Tag = item;
                }
            }
        }
        private Dictionary<string, List<DropdownItem>> GetScheduleLookups()
        {
            var lookups = new Dictionary<string, List<DropdownItem>>();
            
            var routes = _routeService.GetList(new BusTicketSystem.Domain.Models.Route.RouteListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var stations = _busStationService.GetList(new BusTicketSystem.Domain.Models.BusStation.BusStationListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            if (routes != null && stations != null)
            {
                var routeList = new List<DropdownItem>();
                foreach (var r in routes)
                {
                    string dName = stations.FirstOrDefault(s => s.LocationId == r.DepartureLocationId)?.CityName ?? "?";
                    string aName = stations.FirstOrDefault(s => s.LocationId == r.ArrivalLocationId)?.CityName ?? "?";
                    routeList.Add(new DropdownItem { Text = $"{dName} -> {aName}", Value = r.RouteId });
                }
                lookups["RouteId"] = routeList;
            }

            var buses = _busService.GetList(new BusTicketSystem.Domain.Models.Bus.BusListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            if (buses != null)
            {
                lookups["BusId"] = buses.Select(x => new DropdownItem { Text = x.BusName, Value = x.BusId }).ToList();
            }
            return lookups;
        }

        private void AddSchedule(object? s, EventArgs e)
        {
            var req = new BusTicketSystem.Domain.Models.Schedule.ScheduleCreateRequestModel { DepartureDateTime = DateTime.Now, ArrivalDateTime = DateTime.Now.AddHours(2) };
            var dlg = new GenericEditDialog(req, "Add Schedule", new[] { "ScheduleId" }, GetScheduleLookups());
            if (dlg.ShowDialog() == DialogResult.OK) { _scheduleService.Create(req); }
        }
        private void EditSchedule(object? s, EventArgs e)
        {
            if (s == null) return;
            var obj = (BusTicketSystem.Domain.Models.Schedule.ScheduleDto)s;
            var req = new BusTicketSystem.Domain.Models.Schedule.ScheduleEditRequestModel { ScheduleId = obj.ScheduleId, RouteId = obj.RouteId, BusId = obj.BusId, DepartureDateTime = obj.DepartureDateTime, ArrivalDateTime = obj.ArrivalDateTime, TicketPrice = obj.TicketPrice };
            var dlg = new GenericEditDialog(req, "Edit Schedule", new[] { "ScheduleId" }, GetScheduleLookups());
            if (dlg.ShowDialog() == DialogResult.OK) { _scheduleService.Update(req); }
        }
        private void DeleteSchedule(object? s, EventArgs e)
        {
            if (s == null) return;
            var obj = (BusTicketSystem.Domain.Models.Schedule.ScheduleDto)s;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                _scheduleService.Delete(new BusTicketSystem.Domain.Models.Schedule.ScheduleDeleteRequestModel { ScheduleId = obj.ScheduleId });
        }

        // --- MANAGE BOOKINGS ---
        private void LoadAllBookings(DataGridView dgv, int pageNo)
        {
            dgv.Rows.Clear();
            var res = _bookingService.GetBookings(new BookingListRequestModel { PageNo = pageNo, PageSize = GetDynamicPageSize(dgv) });
            var passRes = _passengerService.GetPassengers(new BusTicketSystem.Domain.Models.Passenger.PassengerListRequestModel { PageNo = 1, PageSize = 10000 }).Data;
            var schedRes = _scheduleService.GetList(new BusTicketSystem.Domain.Models.Schedule.ScheduleListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var routeRes = _routeService.GetList(new BusTicketSystem.Domain.Models.Route.RouteListRequestModel { PageNo = 1, PageSize = 1000 }).Data;
            var stnRes = _busStationService.GetList(new BusTicketSystem.Domain.Models.BusStation.BusStationListRequestModel { PageNo = 1, PageSize = 1000 }).Data;

            if (res.IsSuccess && res.Data != null)
            {
                foreach (var item in res.Data)
                {
                    string passName = passRes?.FirstOrDefault(x => x.PassengerId == item.PassengerId)?.Name ?? "Unknown";
                    string routeName = "Unknown";
                    
                    var sch = schedRes?.FirstOrDefault(s => s.ScheduleId == item.ScheduleId);
                    if (sch != null)
                    {
                        var route = routeRes?.FirstOrDefault(r => r.RouteId == sch.RouteId);
                        if (route != null)
                        {
                            string dName = stnRes?.FirstOrDefault(s => s.LocationId == route.DepartureLocationId)?.CityName ?? "?";
                            string aName = stnRes?.FirstOrDefault(s => s.LocationId == route.ArrivalLocationId)?.CityName ?? "?";
                            routeName = $"{dName} -> {aName}";
                        }
                    }

                    int idx = dgv.Rows.Add(item.BookingId.ToString(), passName, routeName, item.BookingDate?.ToString("g") ?? "", $"${item.TotalAmount}", item.Status);
                    dgv.Rows[idx].Tag = item;
                }
            }
        }
    }
}
