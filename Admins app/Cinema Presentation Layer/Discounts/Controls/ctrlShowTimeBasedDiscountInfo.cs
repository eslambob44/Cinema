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

namespace Cinema_Presentation_Layer.Movies.Controls.Discounts
{
    public partial class ctrlShowTimeBasedDiscountInfo : IDiscountInfo
    {
        public ctrlShowTimeBasedDiscountInfo()
        {
            InitializeComponent();
        }

        override async public Task<bool> Find(int DiscountID)
        {
            var Response = await clsDiscount.GetShowTimeBasedDiscount(DiscountID);
            return Find(Response.DTO);
        }

        public ShowTimeBasedDiscountDTO Discount { get; private set; }
        public bool Find(ShowTimeBasedDiscountDTO Discount)
        {
            this.Discount = Discount;
            if (ctrlBaseDiscountInfo1.Find(Discount))
            {
                LoadDiscount();
                return true;
            }
            else
            {
                LoadEmptyForm();
                return false;
            }
        }


        void LoadEmptyForm()
        {
            lblID.Text = "??";
            lblTimeFrom.Text = "??";
            lblTimeTo.Text = "??";
        }



        void LoadDiscount()
        {
            lblID.Text = Discount.ID.ToString();
            lblTimeFrom.Text = Discount.TimeFromTime.ToString("hh:mm tt");
            lblTimeTo.Text = Discount.TimeToTime.ToString("hh:mm tt");
        }
    }
}
