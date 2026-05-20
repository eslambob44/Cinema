using Cenima_API_Later;
using Cinema_Presentation_Layer.Movies.Controls.Discounts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Presentation_Layer.Movies.Controls
{
    public partial class ctrlBaseDiscountInfo : IDiscountInfo
    {
        public ctrlBaseDiscountInfo()
        {
            InitializeComponent();
        }

        public DiscountDTO Discount { get; private set; }

        override public async Task<bool> Find(int DiscountID)
        {
            var Response = await clsDiscount.GetBasicDiscount(DiscountID);
            return Find(Response.DTO);
        }

        public bool Find(DiscountDTO Discount)
        {
            this.Discount = Discount;
            if (this.Discount == null)
            {
                LoadEmptyForm();
                return false;
            }
            else
            {
                LoadDiscount();
                return true;
            }
        }

        void LoadEmptyForm()
        {
            lblDiscountID.Text = "??";
            lblDiscountType.Text = "??";
            lblDiscription.Text = "??";
            lblFrom.Text = "??";
            lblTo.Text = "??";
            lblDiscountPercentage.Text = "??";
        }

        void LoadDiscount()
        {
            lblDiscountID.Text = Discount.DiscountID.ToString();
            lblDiscountType.Text = ((enDiscountType)Discount.DiscountType).ToString();
            lblDiscription.Text = string.IsNullOrEmpty(Discount.Description) ? "No description" : Discount.Description;
            lblFrom.Text = Discount.From.ToString("yyyy-MM-dd");
            lblTo.Text = Discount.To.ToString("yyyy-MM-dd");
            lblDiscountPercentage.Text = (Discount.DiscountPercentage * 100) + "%";
        }

    }
}
