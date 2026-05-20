using API_Layer.API_Calls;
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

namespace Cinema_Client_Presentation.Movies
{
    public partial class frmListMovies : clsBaseForm
    {
        public frmListMovies(bool IsFavorite = false)
        {
            InitializeComponent();
            lblPages.Text = "1";
            btnPrev.Enabled = false;
            this.IsFavorite = IsFavorite;
        }
        int Page = 1;
        bool IsFavorite;



        private async void OnMovieSelected(object sender, EventArgs e)
        {
            ctrlShortMovieInfo ctrl = sender as ctrlShortMovieInfo;
            var Result = await clsMovies.GetMovie(ctrl.movie.movieID);
            if(Result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show(string.Join("\n", Result.Messages), "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            frmMoiveInfo frm = new frmMoiveInfo(Result.Result);
            frm.onFavorite = onFavorite;
            frm.ShowDialog();
            
        }

        private void onFavorite(MovieDTO movie, bool IsFavorite)
        {
            if(IsFavorite)
            {
                flpMovies.Controls.Add(CreateShortMovieControl(movie));
            }
            else
            {
                ctrlShortMovieInfo ctrl = null;
                foreach(ctrlShortMovieInfo c in flpMovies.Controls)
                {
                    if(c.movie.movieID == movie.movieID)
                    {
                        ctrl = c; 
                        break;
                    }
                }


                if(ctrl != null)
                    flpMovies.Controls.Remove(ctrl);


            }
        }

        async Task LoadMovies(int Page , string MovieName = null  , string Genra = null)
        {
            flpMovies.Controls.Clear();
            var Result = 
                new APIResponse<Utility.ListContainer<MovieDTO>>();
            if(!IsFavorite)
                 Result = await clsMovies.GetNowPlayingMovie(Page, MovieName, (Genra=="All")?"":Genra);
            else
                Result = await clsCustomer.GetFavoriteMovies(Page);
            
            if (Result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show(string.Join("\n", Result.Messages));
                this.Close();
            }

            else
            {
                var Movies = Result.Result.Results;
                foreach (var Movie in Movies)
                {
                    
                    flpMovies.Controls.Add(CreateShortMovieControl(Movie));
                }

                lblPages.Text = $"{Result.Result.Page} from {Result.Result.TotalPages}";
                btnPrev.Enabled = Page > 1;
                btnNext.Enabled = Page < Result.Result.TotalPages;
            }
        }

        private ctrlShortMovieInfo CreateShortMovieControl(MovieDTO Movie)
        {
            ctrlShortMovieInfo ctrl = new ctrlShortMovieInfo();
            ctrl.onBtnClick += OnMovieSelected;
            ctrl.BorderStyle = BorderStyle.FixedSingle;
            ctrl.LoadMovie(Movie);
            return ctrl;
        }

        async private void frmListMovies_Load(object sender, EventArgs e)
        {
            await LoadMovies(Page, null, null);
            if (IsFavorite)
            {
                panel2.Visible = false;
                panel2.Enabled = false;
                
                lblHeader.Text = "Favorite movies:";

                flpMovies.Location = new Point(flpMovies.Location.X, flpMovies.Location.Y-62);
                panel1.Location = new Point(panel1.Location.X, panel1.Location.Y-62);
                btnSearch.Location = new Point(btnSearch.Location.X , btnSearch.Location.Y-62);
                this.Size = new Size(this.Size.Width, this.Size.Height-62);
                
                return;
            }
            var Genras = await clsGenra.ListGenras();
            if(Genras.StatusCode == System.Net.HttpStatusCode.OK)
            {
                cbGenras.Items.Add("All");
                foreach(var Genra in Genras.Result)
                {
                    cbGenras.Items.Add(Genra.GenraName);
                }
                cbGenras.SelectedIndex = 0;
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadMovies(Page, txtMovieName.Text, cbGenras.Text);
        }

        private async void btnPrev_Click(object sender, EventArgs e)
        {
            Page -= 1;
            await LoadMovies(Page,txtMovieName.Text, cbGenras.Text);
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            Page += 1;
            await LoadMovies(Page,txtMovieName.Text , cbGenras.Text);
        }
    }
}
