using Cenima_API_Later;
using Cinema_Presentation_Layer.Discounts;
using Cinema_Presentation_Layer.Movies.Controls;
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
    public partial class frmManageDiscounts : clsBaseForm
    {
        public frmManageDiscounts(Action UnAuthorized) : base("Admin,Staff")
        {

            InitializeComponent();
            this.UnAuthorized = UnAuthorized;
        }


        DataTable dtDiscounts;

        async Task LoadForm()
        {
            await LoadDGV();
            await LoadCBFilter();


        }

        void ApplyFilter()
        {
            if (DiscountTypeFilter == enDiscountTypesFilter.All)
                dtDiscounts.DefaultView.RowFilter = "";
            else
                dtDiscounts.DefaultView.RowFilter = "DiscountType = " + (int)DiscountTypeFilter;




        }

        async Task LoadCBFilter()
        {
            var Response = await clsDiscount.ListDiscountTypes();

            if (Response.response == System.Net.HttpStatusCode.Unauthorized)
                HandleUnAuthorizedAccess();
            else if (Response.response == System.Net.HttpStatusCode.Forbidden)
                HandleForbiddenAccess();

            cbDiscountType.Items.Clear();
            cbDiscountType.Items.Add("All");
            foreach(var DiscountType in Response.Discounts)
            {
                cbDiscountType.Items.Add(DiscountType.Discount);
            }
            cbDiscountType.SelectedIndex = 0;

        }

        async Task LoadDGV()
        {
            var Response = await clsDiscount.ListActiveDiscounts();

            if (Response.response == System.Net.HttpStatusCode.Unauthorized)
                HandleUnAuthorizedAccess();
            else if(Response.response == System.Net.HttpStatusCode.Forbidden)
                HandleForbiddenAccess();


            List<DiscountListDTO> discounts = Response.Discounts;
             dtDiscounts = Utility.clsDataTable.ConvertListToDataTable(discounts);

            dgvDiscounts.DataSource = dtDiscounts.DefaultView;

            ApplyFilter();

        }

        async private void frmManageDiscounts_Load(object sender, EventArgs e)
        {
            await LoadForm();
        }

        public enum enDiscountTypesFilter
        {
            All = 0,GlobalDiscount = 1 , MovieBasedDiscount=2,GenraBasedDiscount = 3 , ShowTimeBasedDiscount=4
        }
        enDiscountTypesFilter DiscountTypeFilter=0;
        private void cbDiscountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DiscountTypeFilter = (enDiscountTypesFilter)cbDiscountType.SelectedIndex;
            ApplyFilter();
        }

        int? GetSelectedDiscountID()
        {
            if (dgvDiscounts.SelectedRows.Count == 0) return null;
            else return int.Parse(dgvDiscounts.SelectedRows[0].Cells["DiscountID"].Value.ToString());
        }

        enDiscountType? GetSelectedDiscountType()
        {
            if (dgvDiscounts.SelectedRows.Count == 0) return null;
            else return  (enDiscountType)int.Parse(dgvDiscounts.SelectedRows[0].Cells["DiscountType"].Value.ToString());
        }

        private async void deleteDiscountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int? DiscountID = GetSelectedDiscountID();
            if (DiscountID == null) return;

            var Result = await clsDiscount.DeleteDiscount(DiscountID.Value);
            if (Result == System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("Discount deleted successfully!");
                dgvDiscounts.Rows.Remove(dgvDiscounts.SelectedRows[0]);
            }
            else if (Result == System.Net.HttpStatusCode.BadRequest)
            {
                MessageBox.Show("Can't delete discount");
            }
            else if (Result == System.Net.HttpStatusCode.Unauthorized)
                HandleUnAuthorizedAccess();
            else if (Result == System.Net.HttpStatusCode.Forbidden)
                HandleForbiddenAccess();


        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int? DiscountID = GetSelectedDiscountID();
            if (DiscountID == null) return;

            enDiscountType? DiscountType = GetSelectedDiscountType();
            if (DiscountType == null) return;


            IDiscountInfo ctrl;

            switch (DiscountType)
            {
                case enDiscountType.MovieBasedDiscount:
                    ctrl = new ctrlMovieBasedDiscountInfo();
                    break;
                case enDiscountType.GenraBasedDiscount:
                    ctrl = new ctrlGenraBasedDiscountInfo(); break;
                case enDiscountType.ShowTimeBasedDiscount:
                    ctrl = new ctrlShowTimeBasedDiscountInfo(); break;
                default: ctrl = new ctrlBaseDiscountInfo();break;
            }

            if (ctrl == null) return;
            else
            {
                frmDiscountInfo frm = new frmDiscountInfo(ctrl , DiscountID.Value,UnAuthorized);
                frm.ShowDialog();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        async void button1_Click(object sender, EventArgs e)
        {
            frmAddNewDiscount frm = new frmAddNewDiscount(this.UnAuthorized);
            frm.ShowDialog();

            await LoadDGV();
        }
    }
}
