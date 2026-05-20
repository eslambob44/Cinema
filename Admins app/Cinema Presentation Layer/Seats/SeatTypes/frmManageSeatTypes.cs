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

namespace Cinema_Presentation_Layer.Seats.SeatTypes
{
    public partial class frmManageSeatTypes : clsBaseForm
    {
        public frmManageSeatTypes(Action UnAuthorized) : base("Admin,Staff")
        {
            InitializeComponent();
            this.UnAuthorized = UnAuthorized;
        }

        private DataTable _dtSeatTypes;
        private DataTable dtSeatTypes
        {
            get
            {
                return _dtSeatTypes;
            }
            set
            {
                this._dtSeatTypes = value;
                LoadDGV();
            }
        }

        void LoadDGV()
        {
            this.dgvSeatTypes.DataSource = _dtSeatTypes.DefaultView;
        }



        async private Task LoadForm()
        {
            var Result = await clsSeatTypes.ListSeatTypes();
            if (Result.SeatTypes != null)
            {
                dtSeatTypes = Utility.clsDataTable.ConvertListToDataTable(Result.SeatTypes);
            }
            else if (Result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                HandleUnAuthorizedAccess();
            else if(Result.StatusCode == System.Net.HttpStatusCode.Forbidden)   
                HandleForbiddenAccess();
        }

        async private void frmManageSeatTypes_Load(object sender, EventArgs e)
        {
            await LoadForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        async private void addNewSeatTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditSeatTypes frm = new frmAddEditSeatTypes();
            frm.ShowDialog();
            await LoadForm();
        }

        async private void UpdateSeatTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dgvSeatTypes.SelectedRows.Count >0)
            {
                int SeatTypeID = int.Parse(dgvSeatTypes.SelectedRows[0].Cells["ID"].Value.ToString());
                frmAddEditSeatTypes frm = new frmAddEditSeatTypes(SeatTypeID);
                frm.ShowDialog();
                await LoadForm();
            }
        }
    }
}
