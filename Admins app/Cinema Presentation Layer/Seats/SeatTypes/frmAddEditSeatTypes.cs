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
    public partial class frmAddEditSeatTypes : clsBaseForm
    {


        private SeatTypeDTO SeatType;
        public frmAddEditSeatTypes()
        {
           
            InitializeComponent();
            LoadAddNewForm();
        }

        enum enMode { AddNew, Update }
        enMode Mode;

        private void LoadAddNewForm()
        {
            Mode = enMode.AddNew;
            SeatType = new SeatTypeDTO();
            lblFormTitle.Text = "Add New Seat Type";
            this.Text = lblFormTitle.Text;
        }

        private async Task LoadUpdateFormAsync(int SeatTypeID)
        {
            await FindSeatType(SeatTypeID);
            LoadUpdateForm();

        }

        private  void LoadUpdateForm()
        {
            Mode = enMode.Update;
            lblFormTitle.Text = "Update Seat Type";
            this.Text = lblFormTitle.Text;
            txtSeatType.Enabled = false;
            lblSeatTypeID.Text = SeatType.ID.ToString();
            txtSeatType.Text = SeatType.SeatType;
            txtAdditionalCost.Text = SeatType.AdditionalCost.ToString();


        }


        async private Task FindSeatType(int SeatTypeID)
        {
            var Response = await clsSeatTypes.GetSeatType(SeatTypeID);
            if (Response.StatusCode == System.Net.HttpStatusCode.OK)
                SeatType = Response.SeatType;
            else if (Response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                HandleUnAuthorizedAccess();
            else if (Response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                HandleForbiddenAccess();
            else if (Response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                MessageBox.Show("Cannot find seat type!", "", MessageBoxButtons.OK
                    , MessageBoxIcon.Error);
                this.Close();

            }
        }

        public frmAddEditSeatTypes(int SeatTypeID)
        {
            LoadUpdateFormAsync(SeatTypeID);
            InitializeComponent();
        }

        private void txtAdditionalCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private async void txtSeatType_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSeatType.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSeatType, "Seat type name cannot be empty");
            }
            else if(Mode == enMode.AddNew && (await clsSeatTypes.IsSeatTypeUsedBefore(txtSeatType.Text)).IsUsedBefore)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSeatType, "Seat type name used before!, Use another one");
            }

            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtSeatType, "");
            }
        }

        private void txtAdditionalCost_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAdditionalCost.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAdditionalCost, "Additional cost required");
            }

            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAdditionalCost, "");
            }
        }


        private async Task<bool> SaveSeatType()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    var Response = await clsSeatTypes.AddNewSeatType(SeatType);
                    if (Response.StatusCode == System.Net.HttpStatusCode.Created)

                        return true;
                    else if (Response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        HandleUnAuthorizedAccess();
                    else if (Response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                        HandleForbiddenAccess();
                    break;
                case enMode.Update:
                    var Response2 = await clsSeatTypes.UpdateSeatType(SeatType);
                    if (Response2 == System.Net.HttpStatusCode.OK)
                        return true;
                    else if (Response2 == System.Net.HttpStatusCode.Unauthorized)
                        HandleUnAuthorizedAccess();
                    else if (Response2 == System.Net.HttpStatusCode.Forbidden)
                        HandleForbiddenAccess();
                    break;
            }

            return false;
        }

        private async void btnEnter_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Complete missing data first");
                return;
            }

            SeatType.SeatType = txtSeatType.Text;
            SeatType.AdditionalCost = int.Parse(txtAdditionalCost.Text);

            bool IsSaved = await SaveSeatType();
            if (IsSaved)
            {
                MessageBox.Show("Seat type saved successfully");
                LoadUpdateForm();

            }
            else
            {
                MessageBox.Show("Cant save seat type!");
                return;
            }

            



        }
    }
}
