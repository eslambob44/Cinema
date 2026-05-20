
using Cenima_API_Later;
using Cinema_Presentation_Layer;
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
            foreach (Control c in this.Controls)
                c.Click += AnyChild_Click;
        }

        private void AnyChild_Click(object sender, EventArgs e)
        {
            onClick?.Invoke(this, EventArgs.Empty);
        }

        public MovieDTO movie { get;private set; }
        public event EventHandler onClick;
        public bool Check
        {
            get { return guna2CheckBox1.Checked; }
            set
            {
                guna2CheckBox1.Checked = value;
                guna2CheckBox1.Visible= value;
            }
        }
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
            lblMovieName.Text = movie.Name;
            lblBreef.Text = $"{movie.ReleaseDate.Year}•{string.Join("|", movie.Genras)}•{movie.DurationMinutes / 60}h {movie.DurationMinutes % 60}m";
            lblRating.Text = movie.Rating.ToString();
            pbMovieImage.Image = await Utility.clsInternet.DownloadImageFromInternet(
                movie.PosterPath);
            
        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
