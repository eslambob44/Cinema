using Cenima_API_Later;
using Cinema_Presentation_Layer.Movies.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TMDbLib.Objects.General;
using TMDbLib.Objects.Movies;
using TMDbLib.Objects.Search;

namespace Cinema_Presentation_Layer.Movies
{
    public partial class frmscheduleMovie : clsBaseForm
    {
        public frmscheduleMovie(Action UnAuthorized) : base("Admin,Staff")
        {
            this.UnAuthorized = UnAuthorized;
            InitializeComponent();
            dtpMovieShowDate.MinDate = DateTime.Now;
        }

        int Page = 1;

        Movie _SelectedMovie;
        DateTime _ShowTimeEnd;
        DateTime _ShowTimeStart
        {
            get {
                return new DateTime(dtpMovieShowDate.Value.Year, dtpMovieShowDate.Value.Month, dtpMovieShowDate.Value.Day
                , dtpMovieShowTime.Value.Hour, dtpMovieShowTime.Value.Minute, dtpMovieShowTime.Value.Second);
            }
        }
        Movie SelectedMovie
        {
            get { return _SelectedMovie; }
            set
            {
                _SelectedMovie = value;
                if (_SelectedMovie != null) lblSelectedMovie.Text = _SelectedMovie.Title;
                else lblSelectedMovie.Text = "??";
            }
        }

        async private void OnSelectedMovie(object sender, EventArgs e)
        {
            ctrlShortTMDBMovieInfo ctrl = sender as ctrlShortTMDBMovieInfo;

            bool IsCheckedPreviously = ctrl.Checked;
            foreach (ctrlShortTMDBMovieInfo ctrl2 in flowLayoutPanel1.Controls)
            {
                ctrl2.Checked = false;
            }
            ctrl.Checked = !IsCheckedPreviously;
            MoviePanel.Enabled = !IsCheckedPreviously;
            if (ctrl.Checked)
            {
                var Response = await clsTMDBMovie.GetMovieByID(ctrl.movie.Id);
                if (Response.ResponseCode == HttpStatusCode.OK)
                {

                    SelectedMovie = Response.movie;
                    CalculateStartAndEndOfAMovie();
                }
                else if (Response.ResponseCode == HttpStatusCode.Unauthorized)
                    HandleUnAuthorizedAccess();
                else if (Response.ResponseCode == HttpStatusCode.Forbidden)
                    HandleForbiddenAccess();
            }
            else SelectedMovie = null;
        }
        

        async void LoadMovies(Func<Task<(HttpStatusCode ResponseCode, SearchContainer<SearchMovie> Movies)>> getMovie)
        {
            if (getMovie == null) return;


            var Response = await getMovie.Invoke();

            if (Response.ResponseCode == System.Net.HttpStatusCode.Unauthorized) HandleUnAuthorizedAccess();
            else if (Response.ResponseCode == System.Net.HttpStatusCode.Forbidden) HandleForbiddenAccess();

            else if (Response.ResponseCode != HttpStatusCode.OK) this.Close();

            flowLayoutPanel1.Controls.Clear();
            foreach (var movie in Response.Movies.Results.OrderByDescending(movie=>movie.Popularity))
            {
                ctrlShortTMDBMovieInfo ctrl = new ctrlShortTMDBMovieInfo();
                ctrl.Cursor = Cursors.Hand;
                ctrl.MoviePressed += OnSelectedMovie;
                ctrl.ShowMovie(movie);
                flowLayoutPanel1.Controls.Add(ctrl);
            }

            lblPages.Text = $"{Response.Movies.Page} of {Response.Movies.TotalPages}";
            if (Response.Movies.TotalPages == Page) btnNext.Enabled = false;
            else btnNext.Enabled = true;

            if (Response.Movies.Page == 1) btnPrev.Enabled = false;
            else btnPrev.Enabled = true;


        }

        private async void frmscheduleMovie_Shown(object sender, EventArgs e)
        {
            base.OnShownEvent(sender, e);

            LoadMovies(() => clsTMDBMovie.GetNowPlayingMovies(Page));

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            MoviePanel.Enabled = false;
            SelectedMovie = null;
            Page = 1;
            if (string.IsNullOrEmpty(txtSearch.Text)) LoadMovies(() => clsTMDBMovie.GetNowPlayingMovies(Page));
            else LoadMovies(() => clsTMDBMovie.ListMoviesByName(txtSearch.Text, Page));


        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            MoviePanel.Enabled = false;
            SelectedMovie = null;
            Page++;
            if (string.IsNullOrEmpty(txtSearch.Text)) LoadMovies(() => clsTMDBMovie.GetNowPlayingMovies(Page));
            else LoadMovies(() => clsTMDBMovie.ListMoviesByName(txtSearch.Text, Page));


        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            MoviePanel.Enabled = false;
            SelectedMovie = null;
            Page--;
            if (string.IsNullOrEmpty(txtSearch.Text)) LoadMovies(() => clsTMDBMovie.GetNowPlayingMovies(Page));
            else LoadMovies(() => clsTMDBMovie.ListMoviesByName(txtSearch.Text, Page));

        }

        async private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            var Response = await clsMovie.ScheduleMovieTime(new ShowTime()
            {
                MovieID = _SelectedMovie.Id,
                Start = _ShowTimeStart,
                End = _ShowTimeEnd,
                TicketPrice = double.Parse(txtPrice.Text)
            });


            if (Response.response == HttpStatusCode.Unauthorized) HandleUnAuthorizedAccess();
            else if(Response.response == HttpStatusCode.Forbidden) HandleForbiddenAccess();
            else
            {
                if(Response.response == HttpStatusCode.OK)
                {
                    MessageBox.Show("Movie Schedule Successfully");
                }
                else
                {
                    MessageBox.Show("Failed to Schedule movie", "", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }



        }

        private async void dtpMovieShowTime_Validating(object sender, CancelEventArgs e)
        {
            CalculateStartAndEndOfAMovie();

            var Response = await clsMovie.GetTimesOverlappingWithStartAndEndTimes(_ShowTimeStart, _ShowTimeEnd);

            if (Response.response == HttpStatusCode.Unauthorized) HandleUnAuthorizedAccess();
            else if(Response.response == HttpStatusCode.Forbidden) HandleForbiddenAccess();
            
            if(Response.ShowTimes.Count==0)
            {
                e.Cancel = false;
                errorProvider1.SetError(dtpMovieShowTime, "");
            }
            else
            {
                var Response2 = await clsMovie.GetShowTimesInDay(dtpMovieShowDate.Value);
                if (Response2.response == HttpStatusCode.Unauthorized) HandleUnAuthorizedAccess();
                else if (Response2.response == HttpStatusCode.Forbidden) HandleForbiddenAccess();

                e.Cancel = true;
                errorProvider1.SetError(dtpMovieShowTime, "Cannot set the movie date at this time!");
                MessageBox.Show(string.Join("\n", Response2.ShowTimes.Select
                    (ShowTime => $"{ShowTime.Start.ToString(@"hh\:mm\ tt ")}:{ShowTime.End.ToString(@"hh\:mm\ tt ")}")
                    ), "Show Times in " + dtpMovieShowDate.Value.Date.ToString(),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }

        private DateTime GetNextCorrectTime(DateTime time)
        {
            if (time.Minute != 0&&time.Minute %15!= 0)
            {
                time = time.AddMinutes(
                    15 - (time.Minute % 15));
            }
            return time;
        }
        private void CalculateStartAndEndOfAMovie()
        {
            dtpMovieShowTime.Value = GetNextCorrectTime(dtpMovieShowTime.Value);
            int DurationMinutes = _SelectedMovie.Runtime.Value;
            _ShowTimeEnd = GetNextCorrectTime(_ShowTimeStart.AddMinutes(DurationMinutes));
            lblEndTime.Text = "End at: " + _ShowTimeEnd.ToString(@"hh\:mm\ tt ");
        }

        private void guna2TextBox1_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPrice.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPrice, "Must enter price");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPrice, "");
            }
        }

        private void frmscheduleMovie_Load(object sender, EventArgs e)
        {
            dtpMovieShowTime.Value = GetNextCorrectTime(DateTime.Now);
        }



        private void button1_Click(object sender, EventArgs e)
        {
            frmListShowTimes frm = new frmListShowTimes(UnAuthorized);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
