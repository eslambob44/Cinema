using API_Layer.API_Calls;
using Cinema_Client_Presentation.Movies.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Client_Presentation.Movies
{
    public partial class frmMoiveInfo : clsBaseForm
    {
        private readonly MovieWithShowTimesDTO _movieDTO;
        private readonly long? _prevBookingID;

        public frmMoiveInfo(MovieWithShowTimesDTO MovieDTO , long? PrevBookingID = null )
        {
            InitializeComponent();
            _movieDTO = MovieDTO;
            _prevBookingID = PrevBookingID;
        }

        DateTime? _selectedDate = null;
        public Action<MovieDTO, bool> onFavorite;

        private void LoadDates()
        {
            if(_movieDTO.ShowTimes == null || _movieDTO.ShowTimes.Count == 0)
            {
                panel1.Visible = false;
                lblDateTitle.Text = "No available times for this movie!";
                return;
            }

            foreach(var Date in _movieDTO.ShowTimes.Select(s=>s.start.Date).Distinct())
            {
                ctrlDateButton btn = new ctrlDateButton();
                btn.Size = new Size(65, 64);
                btn.BorderColor = Color.DarkRed;
                btn.FillColor = Color.White;
                btn.ForeColor = Color.Black;
                btn.BorderThickness = 2;
                btn.Date =Date;
                btn.Click += onButtonDateClicked;
                flowLayoutPanel1.Controls.Add(btn);
            }
        }

        private void onButtonDateClicked(object sender , EventArgs e)
        {
            ctrlDateButton btn = (ctrlDateButton)sender;
            foreach(ctrlDateButton ctrl in flowLayoutPanel1.Controls)
            {
                ctrl.FillColor = Color.White;
                ctrl.ForeColor = Color.Black;
            }
            btn.FillColor = Color.DarkRed;
            btn.ForeColor = Color.White;
            this._selectedDate = btn.Date;

        }

        async private void frmMoiveInfo_Load(object sender, EventArgs e)
        {
            bool IsFavorite = false;
            if(Settings.DTO != null)
            {
                var Result = await clsCustomer.IsMovieInFavorite(_movieDTO.Movie.movieID);
                IsFavorite = Result.Result;
            }
            ctrlMovieInfo1.LoadMovie(_movieDTO.Movie,IsFavorite);
            LoadDates();

        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if(Settings.DTO == null)
            {
                MessageBox.Show("You have to login first in order to book movies", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(_selectedDate is null)
            {
                MessageBox.Show("Choose date first!","Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmBookMovie frm = new frmBookMovie(_movieDTO, _selectedDate.Value.Date,_prevBookingID);
            frm.ShowDialog();

            if (_prevBookingID != null)
                this.Close();
        }

        private async void ctrlMovieInfo1_OnFavoriteMovieButtonClick(object sender, EventArgs e)
        {

            bool IsFavorite = ctrlMovieInfo1.IsFavorite;
            Func<long, Task<APIResponse>> del;
            if (IsFavorite)
            {
                del = clsCustomer.RemoveMovieFromFavorite;
            }
            else
            {
                del = clsCustomer.AddMovieToFavorite;
            }


            var Result = await del?.Invoke(_movieDTO.Movie.movieID);
            if(Result.StatusCode ==System.Net.HttpStatusCode.OK)
            {
                ctrlMovieInfo1.IsFavorite = !IsFavorite;
                onFavorite?.Invoke(ctrlMovieInfo1.Movie, ctrlMovieInfo1.IsFavorite);    
            }
            else
            {
                MessageBox.Show(string.Join("\n", Result.Messages));
            }
        }
    }
}
