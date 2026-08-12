using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using BusTicketSystem.Domain.Models.Schedule;
using BusTicketSystem.Domain.Models.Route;

namespace BusTicketSystem.WinFormsApp
{
    public class ScheduleCardControl : UserControl
    {
        private MaterialCard _card;
        private MaterialLabel _lblRoute;
        private MaterialLabel _lblBus;
        private MaterialLabel _lblTime;
        private MaterialLabel _lblPrice;
        private MaterialButton _btnBook;
        
        public ScheduleDto Schedule { get; private set; }
        public RouteDto Route { get; private set; }
        private string _depCity;
        private string _arrCity;
        private string _busType;
        private string _companyName;

        public event EventHandler<ScheduleDto> BookClicked;

        public ScheduleCardControl(ScheduleDto schedule, RouteDto route, string depCity, string arrCity, string busType, string companyName)
        {
            Schedule = schedule;
            Route = route;
            _depCity = depCity;
            _arrCity = arrCity;
            _busType = busType;
            _companyName = companyName;
            InitializeComponent();
            PopulateData();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(450, 200);
            this.Margin = new Padding(15);
            this.BackColor = Color.Transparent;

            _card = new MaterialCard();
            _card.Dock = DockStyle.Fill;
            _card.Margin = new Padding(5);

            _lblRoute = new MaterialLabel() { Location = new Point(15, 15), AutoSize = true, FontType = MaterialSkinManager.fontType.H5 };
            _lblBus = new MaterialLabel() { Location = new Point(15, 55), AutoSize = true, FontType = MaterialSkinManager.fontType.H6 };
            _lblTime = new MaterialLabel() { Location = new Point(15, 95), AutoSize = true, FontType = MaterialSkinManager.fontType.Subtitle1 };
            _lblPrice = new MaterialLabel() { Location = new Point(15, 135), AutoSize = true, FontType = MaterialSkinManager.fontType.H6 };
            
            _btnBook = new MaterialButton() { Text = "BOOK SEAT", Location = new Point(300, 140), AutoSize = true, Size = new Size(120, 48) };
            _btnBook.Click += (s, e) => BookClicked?.Invoke(this, Schedule);

            _card.Controls.Add(_lblRoute);
            _card.Controls.Add(_lblBus);
            _card.Controls.Add(_lblTime);
            _card.Controls.Add(_lblPrice);
            _card.Controls.Add(_btnBook);

            this.Controls.Add(_card);
        }

        private void PopulateData()
        {
            if (Schedule != null)
            {
                _lblRoute.Text = $"Route: {_depCity} to {_arrCity}"; 
                _lblBus.Text = $"Bus: {_companyName} - {_busType}"; 
                _lblTime.Text = $"Dep: {Schedule.DepartureDateTime:g} - Arr: {Schedule.ArrivalDateTime:g}";
                _lblPrice.Text = $"Price: ${Schedule.TicketPrice}";
            }
        }
    }
}
