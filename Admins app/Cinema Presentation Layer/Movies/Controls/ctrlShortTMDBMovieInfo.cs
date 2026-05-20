using Cenima_API_Later;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TMDbLib.Objects.Search;
using Utility;

namespace Cinema_Presentation_Layer.Movies.Controls
{
    public partial class ctrlShortTMDBMovieInfo : clsBaseControl
    {
        public event EventHandler MoviePressed;

        private void AnyChild_Click(object sender, EventArgs e)
        {
            MoviePressed?.Invoke(this, EventArgs.Empty);
        }

        public ctrlShortTMDBMovieInfo()
        {
            InitializeComponent();
            foreach (Control c in this.Controls)
                c.Click += AnyChild_Click;
        }


        public SearchMovie movie { get; private set; }

        public bool Checked
        {
            get { return guna2CheckBox1.Checked; }
            set
            {
                guna2CheckBox1.Checked = value;
                guna2CheckBox1.Visible = value; 
            }
        }

        async private Task LoadMovieImage()
        {
            if (movie == null) return;
            else
            {
                var Response = await clsTMDBMovie.GetImageUrl(movie.PosterPath);
                if (Response.ResponseCode == System.Net.HttpStatusCode.OK)
                {
                    Image image = await clsInternet.DownloadImageFromInternet(Response.URL);
                    pictureBox1.Image = image;
                }
            }
        }


        public async Task<bool> ShowMovie(SearchMovie movie)
        {
            this.movie = movie;
            if (movie == null)
            {

                ShowEmptyForm();
                return false;
            }
            else
            {
                await LoadForm();
                return true;
            }
        }

        private void ShowEmptyForm()
        {
            Checked= false;
            pictureBox1.Image = null;
            lblReleaseDate.Text = "??";
            lblMovieName.Text = "??";
            lblNumberOfVotes.Text = "??";
            lblRanking.Text = "??";
        }

        async private Task LoadForm()
        {
            Task task = LoadMovieImage();
            lblMovieName.Text = movie.Title;
            lblNumberOfVotes.Text = movie.VoteCount.ToString()+" Votes";
            lblRanking.Text = movie.VoteAverage.ToString();
            lblReleaseDate.Text = movie.ReleaseDate.ToString();


            await task;

        }

        
    }
}
