using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BusTicketSystem.WinFormsApp
{
    public static class CustomWindowControls
    {
        public static void Attach(Form form)
        {
            form.ControlBox = true;
        }
    }
}
