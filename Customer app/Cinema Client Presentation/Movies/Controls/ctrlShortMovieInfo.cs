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

namespace Cinema_Client_Presentation.Movies.Controllers
{
    public partial class ctrlShortMovieInfo : clsBaseControl
    {
        public ctrlShortMovieInfo()
        {
            InitializeComponent();
        }

        public MovieDTO movie { get;private set; }
        public event EventHandler onBtnClick;
        public void LoadMovie(MovieDTO movie)
        {
            this.movie = movie;
            if (movie == null)
                LoadEmptyForm();
            else
                LoadForm();
        }

        private void LoadEmptyForm()
        {
            pbMovieImage.Image = null;
            lblBreef.Text = "??";
            lblMovieName.Text = "??";
            lblRating.Text = "??";
        }
        async public void LoadForm()
        {
            lblMovieName.Text = movie.name;
            lblBreef.Text = $"{movie.releaseDate.Year}•{string.Join("|", movie.genras)}•{movie.durationMinutes / 60}h {movie.durationMinutes % 60}m";
            lblRating.Text = movie.rating.ToString();
            pbMovieImage.Image = await Utility.clsInternet.DownloadImageFromInternet(
                movie.posterPath);
            
        }

        private void btnBuyTickets_Click(object sender, EventArgs e)
        {
            onBtnClick?.Invoke(this, EventArgs.Empty);
        }
    }
}
