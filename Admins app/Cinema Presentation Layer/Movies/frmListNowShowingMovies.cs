using Cenima_API_Later;
using CenimaApiLayer;
using Cinema_Client_Presentation.Movies.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Presentation_Layer.Movies
{
    public partial class frmListNowShowingMovies : clsBaseForm
    {


        public Action<MovieDTO> onSelectMovie;
        private ctrlShortMovieInfo _EnabledControl = null;
        private int _Page = 1;
        public frmListNowShowingMovies(Action<MovieDTO> onSelectMovie) : base("Admin,Staff")
        {
            InitializeComponent();
            this.onSelectMovie = onSelectMovie;

        }





        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void onCtrlShortMovieInfoChecked(object sender, EventArgs e)
        {
            if (_EnabledControl != null)
                _EnabledControl.Check = false;

            ctrlShortMovieInfo ctrl = sender as ctrlShortMovieInfo;
            if(ctrl != null)
            {
                ctrl.Check = true;
                

            }
            _EnabledControl = ctrl;
            if (_EnabledControl == null)
                return;

            MovieDTO movie = _EnabledControl.movie;
            if (movie == null) return;

            onSelectMovie?.Invoke(movie);
        }

        private void LoadMovies(ListContainer<MovieDTO> movies)
        {
            lblPages.Text = $"{movies.Page} From {movies.TotalPages}";
            btnNext.Enabled = _Page < movies.TotalPages;
            btnPrev.Enabled = _Page > 1;
            flowLayoutPanel1.Controls.Clear();
            foreach(var Movie in movies.Results)
            {
                ctrlShortMovieInfo ctrl = new ctrlShortMovieInfo();
                ctrl.onClick += onCtrlShortMovieInfoChecked;
                ctrl.Cursor = Cursors.Hand;
                ctrl.LoadMovie(Movie);
                flowLayoutPanel1.Controls.Add(ctrl);
            }
        }


        async private void btnSearch_Click(object sender, EventArgs e)
        {
            var Result = await clsMovie.ListNowPlayingMovies(_Page, txtSearch.Text);
            if(Result.response == System.Net.HttpStatusCode.OK)
            {
                _EnabledControl = null;
                LoadMovies(Result.Movies);
            }
            else
            {
                MessageBox.Show("Can't find movie");
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            _Page--;
            btnSearch.PerformClick();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _Page++;
            btnSearch.PerformClick();
        }

        async private void frmListNowShowingMovies_Load(object sender, EventArgs e)
        {
            var Result = await clsMovie.ListNowPlayingMovies(_Page);
            if (Result.response == System.Net.HttpStatusCode.OK)
                LoadMovies(Result.Movies);
            else
            {
                MessageBox.Show("Can't load movies!");
                this.Close();
            }
        }
    }
}
