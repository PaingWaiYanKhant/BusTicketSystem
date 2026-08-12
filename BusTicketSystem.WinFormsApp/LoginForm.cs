using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace BusTicketSystem.WinFormsApp
{
    public class LoginForm : MaterialForm
    {
        private MaterialButton btnOperator;
        private MaterialButton btnAdmin;
        private readonly IServiceProvider _serviceProvider;

        public LoginForm(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            InitializeComponent();
            InitializeMaterialSkin();
        }

        private void InitializeMaterialSkin()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            
            // Palette: Milktea (Primary), White (Background), Red/Orange (Accent)
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Brown500,    // Primary - MilkTea-ish Brown
                Primary.Brown700,    // Dark Primary
                Primary.Brown100,    // Light Primary
                Accent.DeepOrange200,// Accent - Orange
                TextShade.WHITE      // Text Shade
            );
        }

        private void InitializeComponent()
        {
            this.btnOperator = new MaterialButton();
            this.btnAdmin = new MaterialButton();
            
            this.SuspendLayout();

            // 
            // btnOperator
            // 
            this.btnOperator.Text = "OPERATOR";
            this.btnOperator.Location = new Point(50, 100);
            this.btnOperator.Size = new Size(300, 48);
            this.btnOperator.Click += BtnOperator_Click;

            // 
            // btnAdmin
            // 
            this.btnAdmin.Text = "ADMIN";
            this.btnAdmin.Location = new Point(50, 170);
            this.btnAdmin.Size = new Size(300, 48);
            this.btnAdmin.Click += BtnAdmin_Click;

            // 
            // LoginForm
            // 
            this.ClientSize = new Size(400, 320);
            this.Controls.Add(this.btnOperator);
            this.Controls.Add(this.btnAdmin);
            this.Name = "LoginForm";
            this.Text = "Bus Ticket System - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void BtnAdmin_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var adminForm = _serviceProvider.GetRequiredService<AdminMainForm>();
            adminForm.FormClosed += (s, args) => this.Close();
            adminForm.Show();
        }

        private void BtnOperator_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var userForm = _serviceProvider.GetRequiredService<UserMainForm>();
            userForm.FormClosed += (s, args) => this.Close();
            userForm.Show();
        }
    }
}
