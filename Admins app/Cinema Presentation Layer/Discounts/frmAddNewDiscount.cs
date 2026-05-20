using Cenima_API_Later;
using Cinema_Presentation_Layer.Movies;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.HtmlControls;
using System.Windows.Forms;

namespace Cinema_Presentation_Layer.Discounts
{
    public partial class frmAddNewDiscount : clsBaseForm
    {

        enDiscountType DiscountType = enDiscountType.GlobalDiscounts;
        DiscountDTO Discount;
        MovieDTO movieDiscountMovie;

        public frmAddNewDiscount(Action UnAuthorized) : base ("Admin,Staff")
        {
            InitializeComponent();
            this.UnAuthorized = UnAuthorized;
        }


        async Task LoadDisocuntTypes()
        {
            var Response = await clsDiscount.ListDiscountTypes();
            if (Response.response == System.Net.HttpStatusCode.Unauthorized)
                this.HandleUnAuthorizedAccess();
            else if (Response.response == System.Net.HttpStatusCode.Forbidden)
                this.HandleForbiddenAccess();

            foreach (var DiscountType in Response.Discounts)
            {
                cbDiscountTypes.Items.Add(DiscountType.Discount);
            }
            cbDiscountTypes.SelectedIndex = 0;
        }

        async Task LoadGenras()
        {
            var Response = await clsGenra.ListGenras();
            if (Response.response == System.Net.HttpStatusCode.Unauthorized)
                this.HandleUnAuthorizedAccess();
            else if (Response.response == System.Net.HttpStatusCode.Forbidden)
                this.HandleForbiddenAccess();

            foreach (var DiscountType in Response.Genras)
            {
                cbGenra.Items.Add(DiscountType.GenraName);
            }
            cbGenra.SelectedIndex = 0;

        }


        async Task LoadForm()
        {
            dtpDiscountFrom.MinDate = DateTime.Now;
            dtpDiscountTo.MinDate = DateTime.Now;
            Task task = LoadDisocuntTypes();
            Task task2 = LoadGenras();

            await Task.WhenAll(task,task2);


            
        }

        async private void frmAddNewDiscount_Load(object sender, EventArgs e)
        {
            await LoadForm();
        }

        private void cbDiscountTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            DiscountType  = (enDiscountType)cbDiscountTypes.SelectedIndex+1;

            lblGenra.Visible = false;
            lblMovie.Visible = false;
            lblMovieName.Visible = false;
            lblTimeFrom.Visible = false;
            lblTimeTo.Visible = false;
            btnSelectMovie.Visible = false;
            cbGenra.Visible = false;
            dtpTimeFrom.Visible = false;
            dtpTimeTo.Visible = false;

            switch(DiscountType)
            {
                case enDiscountType.MovieBasedDiscount:
                    lblMovie.Visible = true;
                    btnSelectMovie.Visible=true;
                    lblMovieName.Visible=true;
                    break;
                case enDiscountType.ShowTimeBasedDiscount:
                    lblTimeFrom.Visible = true;
                    dtpTimeFrom .Visible = true;
                    lblTimeTo.Visible = true;
                    dtpTimeTo .Visible = true;
                    break;
                case enDiscountType.GenraBasedDiscount:
                    lblGenra.Visible = true;
                    cbGenra .Visible = true;
                    break ;

            }
           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        async Task<int?> SaveGlobalDiscount()
        {
            

            DiscountDTO Discount = new DiscountDTO();
            FillBaseDiscount(Discount);

            var Response = await clsDiscount.AddNewGlobalDiscount(Discount);
            if(Response.ResponseCode == System.Net.HttpStatusCode.Unauthorized)
            {
                this.HandleUnAuthorizedAccess();
                return null;
            }
            else if(Response.ResponseCode == System.Net.HttpStatusCode.Forbidden)
            {
                this.HandleForbiddenAccess();
                return null;
            }
            else if(Response.ResponseCode != System.Net.HttpStatusCode.OK) return null;
            return Response.DTO.DiscountID;
        }

        async Task<int?> SaveGenraBasedDiscount()
        {
            GenraBasedDiscountDTO Discount = new GenraBasedDiscountDTO();
            FillBaseDiscount(Discount);
            var Response1 = await clsGenra.GetGenra(cbGenra.Text);
            int GenraID;
            if (Response1.response == System.Net.HttpStatusCode.Unauthorized)
            {
                this.HandleUnAuthorizedAccess();
                return null;
            }
            else if (Response1.response == System.Net.HttpStatusCode.Forbidden)
            {
                this.HandleForbiddenAccess();
                return null;
            }
            else if (Response1.response != System.Net.HttpStatusCode.OK) return null;
            else
            {
                GenraID = Response1.Genra.GenraID;
            }

            Discount.GenraID = (short)GenraID;

            var Response2 = await clsDiscount.AddNewGenraDiscount(Discount);


            if (Response2.ResponseCode == System.Net.HttpStatusCode.Unauthorized)
            {
                this.HandleUnAuthorizedAccess();
                return null;
            }
            else if (Response2.ResponseCode == System.Net.HttpStatusCode.Forbidden)
            {
                this.HandleForbiddenAccess();
                return null;
            }
            else if (Response2.ResponseCode != System.Net.HttpStatusCode.OK) return null;
            else
            {
                return Response2.DTO.DiscountID;
            }


        }


        async Task<int?> SaveShowTimeBasedDiscount()
        {
            ShowTimeBasedDiscountDTO Discount = new ShowTimeBasedDiscountDTO();
            FillBaseDiscount(Discount);

            Discount.TimeFromTime = TimeOnly.FromTimeSpan(dtpTimeFrom.Value.TimeOfDay);
            Discount.TimeToTime = TimeOnly.FromTimeSpan(dtpTimeTo.Value.TimeOfDay);


            var Response = await clsDiscount.AddNewShowTimeDiscount(Discount);
            if (Response.ResponseCode== System.Net.HttpStatusCode.Unauthorized)
            {
                this.HandleUnAuthorizedAccess();
                return null;
            }
            else if (Response.ResponseCode == System.Net.HttpStatusCode.Forbidden)
            {
                this.HandleForbiddenAccess();
                return null;
            }
            else if (Response.ResponseCode != System.Net.HttpStatusCode.OK) return null;
            else
            {
                return Response.DTO.DiscountID;
            }




        }

        private async Task<int?> SaveMovieBasedDiscount()
        {
            if (movieDiscountMovie == null) return null;
            MovieBasedDiscountDTO Discount = new MovieBasedDiscountDTO();
            FillBaseDiscount(Discount);
            Discount.MovieID = movieDiscountMovie.MovieID;
            var Response = await clsDiscount.AddNewMovieBasedDiscount(Discount);
            if (Response.ResponseCode == System.Net.HttpStatusCode.Unauthorized)
            {
                this.HandleUnAuthorizedAccess();
                return null;
            }
            else if (Response.ResponseCode == System.Net.HttpStatusCode.Forbidden)
            {
                this.HandleForbiddenAccess();
                return null;
            }
            else if (Response.ResponseCode != System.Net.HttpStatusCode.OK) return null;
            else
            {
                return Response.DTO.DiscountID;
            }
        }

        private void FillBaseDiscount(DiscountDTO Discount) 
        {
            Discount.DiscountPercentage = (float)nupDiscountPercentage.Value / 100;
            Discount.From = dtpDiscountFrom.Value.Date;
            Discount.To = dtpDiscountTo.Value.Date;
            Discount.Description = txtDescription.Text;

        }

        async private void btnAdd_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren()) return;

           

            int? DiscountID = null;
            switch (DiscountType)
            {
                case enDiscountType.GlobalDiscounts:
                    DiscountID = await SaveGlobalDiscount();
                    break;
                case enDiscountType.GenraBasedDiscount:
                    DiscountID = await SaveGenraBasedDiscount();
                    break;
                case enDiscountType.ShowTimeBasedDiscount:
                    DiscountID = await SaveShowTimeBasedDiscount();
                    break;
                case enDiscountType.MovieBasedDiscount:
                    DiscountID = await SaveMovieBasedDiscount();
                    break;
            }

            if(DiscountID != null)
            {
                lblDiscountID.Text = DiscountID.ToString();
                MessageBox.Show("Discount Saved Successfully");
                panel1.Enabled = false;
                btnClose.Enabled = true;
            }
        }

        

        private void btnSelectMovie_Validating(object sender, CancelEventArgs e)
        {
            if (btnSelectMovie.Visible)
            {
                if(lblMovieName.Text == "??")
                {
                    e.Cancel = true;
                    errorProvider1.SetError(btnSelectMovie, "Must select movie");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(btnSelectMovie, "");
                }

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(btnSelectMovie, "");
            }
        }

        private void dtpTimeTo_Validating(object sender, CancelEventArgs e)
        {
            if (dtpTimeTo.Visible)
            {
                if(dtpTimeTo.Value.Hour < dtpTimeFrom.Value.Hour || 
                    (dtpTimeTo.Value.Hour == dtpTimeFrom.Value.Hour && 
                    dtpTimeTo.Value.Minute <= dtpTimeFrom.Value.Minute))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(dtpTimeTo, "Time to cannot be before time from");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(dtpTimeTo, "");
                }
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(dtpTimeTo, "");
            }
        }

        private void btnSelectMovie_Click(object sender, EventArgs e)
        {
            frmListNowShowingMovies frm = new frmListNowShowingMovies(onSelectMovie);
            frm.ShowDialog();
        }

        private void onSelectMovie(MovieDTO movie)
        {
            this.movieDiscountMovie = movie;
            if(movie != null)
             lblMovieName.Text = movie.Name;
        }

        private void dtpDiscountTo_Validating(object sender, CancelEventArgs e)
        {
            if(dtpDiscountFrom.Value.Date > dtpDiscountTo.Value.Date)
            {
                e.Cancel = true;
                errorProvider1.SetError(dtpDiscountTo,"To date can't be before from date!");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(dtpDiscountTo, "");
            }
        }
    }
}
