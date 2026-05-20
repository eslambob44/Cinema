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

namespace Cinema_Client_Presentation.Movies
{
    public partial class frmListBooking : clsBaseForm
    {
        public frmListBooking():base("Customer")
        {
            InitializeComponent();
        }

        private void CancelBooking(FullMovieBookingDTO booking)
        {
            ctrlBookingInfo ctrl=null;
            foreach(ctrlBookingInfo boo in flowLayoutPanel1.Controls)
            {
                if(boo.Booking.Booking.Id == booking.Booking.Id)
                {
                    ctrl = boo;
                    break;
                }
            }
            if (ctrl == null) return;
            flowLayoutPanel1.Controls.Remove(ctrl);
        }

        async Task LoadBookings()
        {
            flowLayoutPanel1.Controls.Clear();
            var Result = await clsMovieBooking.ListCustomerMovieBookings();
            if (Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                foreach(var Booking in Result.Result)
                {
                    ctrlBookingInfo ctrl = new ctrlBookingInfo();
                    ctrl.LoadBooking(Booking);
                    ctrl.BorderStyle = BorderStyle.FixedSingle;
                    ctrl.ContextMenuStrip = contextMenuStrip1;
                    flowLayoutPanel1.Controls.Add(ctrl);
                }
            }
            else
            {
                MessageBox.Show(string.Join("\n", Result.Messages));
                this.Close();
            }
        }
        async private void frmListBooking_Load(object sender, EventArgs e)
        {
            await LoadBookings();
        }

        private async void cancelBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            ctrlBookingInfo ctrl = (ctrlBookingInfo) contextMenuStrip1.SourceControl;


            bool FullRefund = ctrl.Booking.Booking.Status == MovieBookingDTO.enStatus.Stopped;

            if (ctrl.Booking.Booking.Status == MovieBookingDTO.enStatus.Pending
                || ctrl.Booking.Booking.Status == MovieBookingDTO.enStatus.Timeout)
            {
                var Result = await clsMovieBooking.CancelBooking(ctrl.Booking.Booking.Id,FullRefund:FullRefund);
                if(Result.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    CancelBooking(ctrl.Booking);
                    MessageBox.Show("Booking canceled successfully");
                    
                    return;
                }
                else
                {
                    MessageBox.Show(string.Join("\n", Result.Messages),"", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                frmCancelBooking frm = new frmCancelBooking(ctrl.Booking);
                frm.onCancelBooking += CancelBooking;
                frm.ShowDialog();
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            ctrlBookingInfo ctrl = (ctrlBookingInfo)contextMenuStrip1.SourceControl;
            moveBookingToolStripMenuItem.Enabled = ctrl.Booking.Booking.Status == MovieBookingDTO.enStatus.Stopped;
            cancelBookingToolStripMenuItem.Enabled = (DateTime.Now < ctrl.Booking.Start);
        }

        async private void moveBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ctrlBookingInfo ctrl = (ctrlBookingInfo)contextMenuStrip1.SourceControl;
            if(ctrl.Booking.Booking.Status == MovieBookingDTO.enStatus.Stopped)
            {
                var Movie = await clsMovies.GetMovie(ctrl.Booking.Movie.movieID);
                if(Movie.StatusCode != System.Net.HttpStatusCode.OK )
                {
                    MessageBox.Show("Can't get movie info", "Error", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                frmMoiveInfo frm = new frmMoiveInfo(Movie.Result, ctrl.Booking.Booking.Id);

                frm.ShowDialog();

                await this.LoadBookings();
            }
        }
    }
}
