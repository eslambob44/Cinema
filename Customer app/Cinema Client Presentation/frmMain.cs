using API_Layer.API_Calls;
using Cinema_Client_Presentation.Customer;
using Cinema_Client_Presentation.Movies;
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

namespace Cinema_Client_Presentation
{
    public partial class frmMain : clsBaseForm
    {
        public frmMain()
        {
            InitializeComponent();
        }

        public Action OnLoginFormClose { get; set; }

        bool IsLogout = false;

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!IsLogout)
                OnLoginFormClose?.Invoke();
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            this.contextMenuStrip1.Show(btnProfile, new Point(0, btnProfile.Height));
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IsLogout = true;
            clsCustomer.Logout();
            this.Close();

        }

        private void manageAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageAccount frm = new frmManageAccount();
            frm.ShowDialog();
        }

        private async void frmMain_Load(object sender, EventArgs e)
        {
            var Result = await clsMovies.GetNowPlayingMovie();
            if (Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var Movies = Result.Result.Results.OrderByDescending(m => m.rating)
                    .Take(9);

                foreach (var Movie in Movies)
                {
                    ctrlShortMovieInfo ctrl = new ctrlShortMovieInfo();
                    ctrl.onBtnClick += OnMovieClick;
                    ctrl.LoadMovie(Movie);
                    flpMovies.Controls.Add(ctrl);
                }

            }



        }

        async private void OnMovieClick(object sender, EventArgs e)
        {


            ctrlShortMovieInfo ctrl = sender as ctrlShortMovieInfo;
            var Result = await clsMovies.GetMovie(ctrl.movie.movieID);
            if (Result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show(string.Join("\n", Result.Messages), "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            frmMoiveInfo frm = new frmMoiveInfo(Result.Result);
            frm.ShowDialog();


        }

        private void llblViewAll_Click(object sender, EventArgs e)
        {
            frmListMovies frm = new frmListMovies();
            frm.ShowDialog();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            frmListMovies frm = new frmListMovies(true);
            frm.ShowDialog();
        }

        private void myBookingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListBooking frm = new frmListBooking();
            frm.ShowDialog();
        }
    }
}
