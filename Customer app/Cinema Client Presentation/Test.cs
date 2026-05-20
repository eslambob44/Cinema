using API_Layer.API_Calls;
using Cinema_Client_Presentation.Movies.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Cinema_Client_Presentation
{
    public partial class frmTest : Form
    {
        public frmTest()
        {
            InitializeComponent();
        }

        async private void frmTest_Load(object sender, EventArgs e)
        {
             await clsCustomer.Login("Eslam", "Eslamyasse1.");
            var Result = await clsMovieBooking.ListCustomerMovieBookings();
            if(Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                foreach(var booking in Result.Result)
                {
                    ctrlBookingInfo ctrl = new ctrlBookingInfo();
                    ctrl.LoadBooking(booking);
                    flowLayoutPanel1.Controls.Add(ctrl);
                }
            }

        }
    }
}
