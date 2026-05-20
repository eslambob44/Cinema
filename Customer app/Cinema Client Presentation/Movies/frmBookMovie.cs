using API_Layer.API_Calls;
using Cinema_Client_Presentation.Movies.Controllers;
using Cinema_Client_Presentation.Movies.Controls;
using Cinema_Client_Presentation.Seats.Controls;
using Guna.UI2.WinForms;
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
    public partial class frmBookMovie : clsBaseForm
    {
        private readonly MovieWithShowTimesDTO _movie;
        private readonly DateTime _day;
        private readonly long? prevBookingID;
        private DateTime? _time = null;
        private long? BookingID = null;
        private MovieShowTime ShowTime = null;
        private bool IsConfirmed = false;
        private byte SeatCount = 0;
        private readonly bool _IsMoved = false;



        public frmBookMovie(MovieWithShowTimesDTO Movie, DateTime Day
            , long? PrevBookingID) : base("Customer")
        {
            InitializeComponent();
            _movie = Movie;
            _day = Day;
            prevBookingID = PrevBookingID;
            _IsMoved = (PrevBookingID != null);
        }








        private void LoadTimes()
        {
            foreach (var DateTime in _movie.ShowTimes.Where(s => s.start.Date.Equals(_day.Date))
                .Select(s => s.start))
            {
                ctrlTimeButton btn = new ctrlTimeButton();
                btn.Size = new Size(166, 45);
                btn.BorderColor = Color.DarkRed;
                btn.FillColor = Color.White;
                btn.ForeColor = Color.Black;
                btn.BorderThickness = 2;
                btn.Time = DateTime;
                btn.Click += onButtonDateClicked;
                flowLayoutPanel1.Controls.Add(btn);
            }
        }

        async private void onButtonDateClicked(object sender, EventArgs e)
        {
            Guna2Button btn = sender as Guna2Button;
            foreach (Guna2Button ctrl in flowLayoutPanel1.Controls)
            {
                ctrl.FillColor = Color.White;
                ctrl.ForeColor = Color.Black;

            }
            btn.ForeColor = Color.White;
            btn.FillColor = Color.DarkRed;

            int Hour = int.Parse(
            btn.Text.Substring(0, btn.Text.IndexOf(':')));
            if (btn.Text.Substring(btn.Text.Length - 2, 2) == "PM" && Hour != 12)
                Hour += 12;
            ShowTime = _movie.ShowTimes.Where(s => s.start.TimeOfDay.Hours == Hour
            && s.start.Date.Equals(_day.Date)).FirstOrDefault();
            if (ShowTime != null)
            {
                await LoadShowTimeSeats();
            }


        }

        private async Task LoadShowTimeSeats()
        {
            SeatCount = 0;
            var Result = await clsMovieBooking.ListShowTimeSeats(ShowTime.id);
            if (Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                ctrlShowTimeSeats1.LoadSeats(Result.Result);
                if (_IsMoved)
                {
                    var Seats = await clsMovieBooking.ListBookingSeats(prevBookingID.Value);
                    if (Seats.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        foreach (var Seat in Seats.Result)
                        {
                            if (Seat.IsLocked == 1)
                            {
                                ctrlShowTimeSeat ctrl = ctrlShowTimeSeats1.GetSeat(Seat.SeatID, Seat.SeatRow);
                                if (ctrl != null)
                                {
                                    ctrl.IsBooked = true;
                                    ctrl.Enabled = true;
                                }
                                SeatCount++;


                            }
                        }
                        btnContinue.Enabled = SeatCount > 0;
                    }
                }
                
            }
            else
            {
                MessageBox.Show(string.Join("\n", Result.Messages));
            }
        }

        private void frmBookMovie_Load(object sender, EventArgs e)
        {
            LoadTimes();
            btnContinue.Enabled = false;
        }

        private async void ctrlShowTimeSeats1_onClick(object sender, EventArgs e)
        {
            if (BookingID == null)
            {
                if (_IsMoved)
                {
                    if (!(await InitMovedBooking())) return;
                }
                else
                {
                    if (!(await InitBooking())) return;
                }
                panel1.Enabled = false;
            }

            ctrlShowTimeSeat ctrlSeat = sender as ctrlShowTimeSeat;
            APIResponse Result;
            if (ctrlSeat.IsBooked)
            {
                Result = await clsMovieBooking.RemoveSeatFromBooking(BookingID.Value
                    , ctrlSeat.seat.SeatId);
            }
            else
            {
                if (SeatCount >= 5)
                {
                    MessageBox.Show("You can't book more than 5 seats!", "Warning"
                        , MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Result = await clsMovieBooking.AddSeatToBooking(BookingID.Value,
                    ctrlSeat.seat.SeatId);
            }

            if (Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                ctrlSeat.IsBooked = !ctrlSeat.IsBooked;
                SeatCount += (byte)((ctrlSeat.IsBooked) ? 1 : -1);
                btnContinue.Enabled = SeatCount > 0;

            }
            else
            {
                MessageBox.Show(string.Join("\n", Result.Messages), "Error"
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }








        }

        private async Task<bool> InitBooking(Func<Task<APIResponse<MovieBookingDTO>>> d)
        {
            if (d == null) return false;
            var Result = await d?.Invoke();
            if (Result.StatusCode == System.Net.HttpStatusCode.Created)
            {
                BookingID = Result.Result.Id;
                return true;
            }
            else
            {
                if (Result.Messages.Count != 0)
                {
                    MessageBox.Show(string.Join("\n", Result.Messages), "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                return false;
            }
        }

        private async Task<bool> InitBooking()
        {
            return await InitBooking( () =>clsMovieBooking.InitBooking(ShowTime.id));
        }

        private async Task<bool> InitMovedBooking()
        {
            return await InitBooking(() => clsMovieBooking.InitMovedBooking(new InitMovedBookingReqeust
            {
                PrevBookingID = prevBookingID.Value
                ,
                ShowTimeID = ShowTime.id
            }));
        }

        private async void btnContinue_Click(object sender, EventArgs e)
        {
            if(BookingID==null && _IsMoved )
            {
                var InitResult = await  InitMovedBooking();
                if (!InitResult)
                    return;
            }
            var Result = await clsMovieBooking.SendBookingConfirmationEmail
                (BookingID.Value);
            if (Result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show(string.Join("\n", Result.Messages), "Error"
                     , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmConfirmBooking frm = new frmConfirmBooking(BookingID.Value);

            frm.ConfirmationDel = Confirm;
            frm.ShowDialog();





        }

        private void Confirm()
        {
            IsConfirmed = true;
            this.Close();
        }

        private async void frmBookMovie_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (BookingID == null || IsConfirmed) return;

            var Action = MessageBox.Show("Do you want to cancel this booking?", "Warning",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);



            if (Action == DialogResult.Cancel) e.Cancel = true;

            if (Action == DialogResult.OK)
            {
                var Result = await clsMovieBooking.CancelBooking(BookingID.Value);
                if (Result.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    MessageBox.Show(string.Join("\n", Result.Messages), "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }
    }
}
