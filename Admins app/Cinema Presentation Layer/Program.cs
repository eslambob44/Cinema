using Cinema_Presentation_Layer.Movies;
using Cinema_Presentation_Layer.Movies.Controls;
using Cinema_Presentation_Layer.Movies.Controls.Discounts;
using Cinema_Presentation_Layer.Seats.Seats;
using Cinema_Presentation_Layer.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Presentation_Layer
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
