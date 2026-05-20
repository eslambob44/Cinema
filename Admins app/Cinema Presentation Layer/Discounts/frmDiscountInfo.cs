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

namespace Cinema_Presentation_Layer.Movies
{
    public partial class frmDiscountInfo : clsBaseForm
    {
        public frmDiscountInfo(IDiscountInfo ctrl , int DiscountID , Action UnAuthorized) : base ("Admin,Staff")
        {
            InitializeComponent();
            this.UnAuthorized = UnAuthorized;
            Ctrl = ctrl;
            this.DiscountID = DiscountID;
        }

        public IDiscountInfo Ctrl { get; }
        public int DiscountID { get; }

        private void frmDiscountInfo_Load(object sender, EventArgs e)
        {
            Ctrl.Find(DiscountID);
            flowLayoutPanel1.Controls.Add(Ctrl);
            flowLayoutPanel1.Size = Ctrl.Size + new Size(20,20);
            btnClose.Location = new Point(btnClose.Location.X, flowLayoutPanel1.Size.Height + flowLayoutPanel1.Location.Y);
            this.Size = new Size(this.Size.Width, 90+btnClose.Location.Y);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
