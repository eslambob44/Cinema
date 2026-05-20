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

namespace Cinema_Presentation_Layer.Movies.Controls.Discounts
{
    public partial class ctrlMovieBasedDiscountInfo : IDiscountInfo
    {
        public ctrlMovieBasedDiscountInfo()
        {
            InitializeComponent();
        }


        public MovieBasedDiscountDTO Discount { get; private set; }
        public MovieDTO Movie { get; private set; }

        override public async Task<bool> Find(int DiscountID)
        {
            var Response = await clsDiscount.GetMovieBasedDiscount(DiscountID);
            return await Find(Response.DTO);
        }
        public async Task<bool> Find(MovieBasedDiscountDTO Discount)
        {
            this.Discount = Discount;
            var Response = await clsMovie.GetMovieByID(Discount.MovieID);
            Movie = Response.Movie?.Movie;
            if (Discount != null && Movie != null)
            {
                if (ctrlBaseDiscountInfo1.Find(Discount))
                {
                    LoadDiscount();
                    return true;
                }
            }


            LoadEmptyForm();
            return false;

        }

        void LoadEmptyForm()
        {
            lblMovieName.Text = "??";
            lblID.Text = "??";
            llblShowMovieInfo.Enabled = false;
        }


        void LoadDiscount()
        {
            lblID.Text = Discount.ID.ToString();
            lblMovieName.Text = Movie.Name.ToString();
            llblShowMovieInfo.Enabled = true;
        }
    }
}
