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
    public partial class ctrlGenraBasedDiscountInfo : IDiscountInfo
    {
        public ctrlGenraBasedDiscountInfo()
        {
            InitializeComponent();
        }

        override public async Task<bool> Find(int DiscountID)
        {
            var Response = await clsDiscount.GetGenraBasedDiscount(DiscountID);
            return Find(Response.DTO);
        }

        public GenraBasedDiscountFindResponse Discount { get;private set; }

        public bool Find(GenraBasedDiscountFindResponse Discount)
        {
            this.Discount = Discount;
            if(ctrlBaseDiscountInfo1.Find(Discount))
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
            lblGenra.Text = "??";
            lblID.Text = "??";
        }

        void LoadDiscount()
        {
            lblGenra.Text = Discount.Genra.GenraName;
            lblID.Text = Discount.ID.ToString();
        }


    }
}
