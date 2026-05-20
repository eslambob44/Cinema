using API_Layer.API_Calls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Client_Presentation.Movies.Controls
{
    public partial class ctrlBookingInfo : clsBaseControl
    {

        public FullMovieBookingDTO Booking { get;private set; }
        public ctrlBookingInfo()
        {
            InitializeComponent();
        }

        async public void LoadBooking(FullMovieBookingDTO booking)
        {
            Booking = booking;
            if (Booking == null)
                LoadEmptyForm();
            else
                await LoadForm();
        }

        private void LoadEmptyForm()
        {
            lblDurationTime.Text = "??";
            lblMovieName.Text = "??";
            lblNumberOfTickets.Text = "??";
            lblSeats.Text = "??";
            lblShowTimeStart.Text = "??";
            pictureBox1.ImageLocation = "";
            lblPrice.Text = "??";
            panel1.Visible = true;
            lblStatusPending.Visible = false;
        }

        async private Task LoadForm()
        {
            if (Booking.Booking.Status == MovieBookingDTO.enStatus.Completed)
            {
                panel1.Visible = true;
                lblStatusPending.Visible = false;
                lblNumberOfTickets.Text = Booking.Booking.Seats.Count().ToString();
                lblSeats.Text = string.Join(",", Booking.Booking.Seats
                    .Select(s => $"{s.SeatRow}{s.SeatNumber}"));
                lblPrice.Text = $"{Booking.Booking.Cost}$";
            }
            else 
            {
                panel1.Visible = false;
                lblStatusPending.Visible = true;
                if (Booking.Booking.Status == MovieBookingDTO.enStatus.Pending)
                    lblStatusPending.Text = "booking is pending , go to confirm it or cancel it";
                else if (Booking.Booking.Status == MovieBookingDTO.enStatus.Stopped)
                    lblStatusPending.Text = "booking is stopped , you can either move it or get refund";
            }
            lblShowTimeStart.Text = Booking.Start.ToString("ddd, MMMM dd a\\t hh:mm tt");
            lblDurationTime.Text = $"{Booking.Movie.durationMinutes / 60}h {Booking.Movie.durationMinutes % 60}m";
            lblMovieName.Text = Booking.Movie.name;

            pictureBox1.Image = await Utility.clsInternet.DownloadImageFromInternet
                (Booking.Movie.posterPath);
        }
    }
}
