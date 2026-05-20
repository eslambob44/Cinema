using API_Layer.API_Calls;
using Cinema_Client_Presentation.Properties;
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
    public partial class ctrlMovieInfo : clsBaseControl
    {
        public ctrlMovieInfo()
        {
            InitializeComponent();
        }


        public event EventHandler OnFavoriteMovieButtonClick;

        public MovieDTO Movie { get; private set; }

        private bool _isFavorite;
        public bool IsFavorite 
        {
            get { return _isFavorite; }
            set 
            {
                this._isFavorite = value;
                btnAddToFavorite.Image =
               (_isFavorite) ?
               Resources.games_card_hearts__1_ : Resources.games_card_hearts;

            }
        }
        public void LoadMovie(MovieDTO movie, bool IsFavorite = false)
        {
            Movie = movie;
            this.IsFavorite = IsFavorite;
            if (movie == null)
                LoadEmptyForm();
            else
                LoadForm();
        }

        private async void LoadForm()
        {
            lblBreef.Text =
                $"{Movie.durationMinutes / 60}h {Movie.durationMinutes % 60}m • {string.Join(",", Movie.genras)} {Movie.releaseDate.Year}";
            lblDescription.Text = Movie.description;
            lblMovieName.Text = Movie.name;
            lblRating.Text = Movie.rating.ToString();
            pictureBox1.Image = await Utility.clsInternet.DownloadImageFromInternet(Movie.posterPath);
        }

        private void LoadEmptyForm()
        {
            IsFavorite = false;
            lblBreef.Text = "??";
            lblDescription.Text = "??";
            lblMovieName.Text = "??";
            lblRating.Text = "??";
            pictureBox1.Image = null;
        }

      

        private void btnAddToFavorite_Click(object sender, EventArgs e)
        {
            OnFavoriteMovieButtonClick?.Invoke(this,EventArgs.Empty);
        }
    }
}
