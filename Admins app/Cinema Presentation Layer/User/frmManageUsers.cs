using CenimaApiLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static CenimaApiLayer.clsUser;
using static Cenima_API_Later.clsRole;
using Cenima_API_Later;
using Guna.UI2.WinForms;

namespace Cinema_Presentation_Layer.User
{
    public partial class frmManageUsers : clsBaseForm
    {

        DataTable _dtUsers = new DataTable();

        DataTable dtUsers
        {
            get { return _dtUsers; }
            set
            {
                _dtUsers = value;
                _LoadDGV();
            }
        }

        void _LoadDGV()
        {
            dgvUsers.DataSource = _dtUsers;
            this.ApplyFilter(_Filter, null, dtUsers.DefaultView);
            lblRecords.Text = "Records: " + _dtUsers.Rows.Count;
        }
        public frmManageUsers(Action UnAuthorize) : base("Admin")
        {

            this.UnAuthorized = UnAuthorize;
            InitializeComponent();


        }

        async void LoadCbRoles()
        {
            var Results = await clsRole.List();
            List<RoleDTO> Roles = Results.DTO;

            foreach (RoleDTO role in Roles)
            {
                cbRoles.Items.Add(role.Role);
            }



        }

        async Task LoadFormAsync()
        {

            var task = clsUser.List();

            (HttpStatusCode, List<ResponseUserDTO>) response = await task;

            if (response.Item1 == HttpStatusCode.Unauthorized)
            {
                HandleUnAuthorizedAccess();
                return;
            }
            else if (response.Item1 == HttpStatusCode.Forbidden)
            {
                HandleForbiddenAccess();
            }
            else

            {
                List<ResponseUserDTO> Users = response.Item2;
                dtUsers = Utility.clsDataTable.ConvertListToDataTable(Users);
                LoadCbRoles();
                cbFilter.SelectedIndex = 0;

            }

        }

        private async void frmManageUsers_LoadAsync(object sender, EventArgs e)
        {


        }
        enum enFilter { [None] All = 0, [IntFilter] userID = 1, userName = 2, email = 3, [MultipleChoices("All")] isActive = 4, [MultipleChoices("All")] Role = 5 }
        enFilter _Filter;
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = false;
            cbRoles.Visible = false;
            cbIsActive.Visible = false;
            txtFilter.Text = "";

            _Filter = (enFilter)cbFilter.SelectedIndex;
            switch (_Filter)
            {
                case enFilter.All:

                    break;
                case enFilter.Role:
                    cbRoles.Visible = true;
                    cbRoles.SelectedIndex = 0;
                    break;
                case enFilter.isActive:
                    cbIsActive.Visible = true;
                    cbIsActive.SelectedIndex = 0;
                    break;
                default:
                    txtFilter.Visible = true;
                    break;
            }

            this.ApplyFilter(_Filter, null, dtUsers.DefaultView);


        }



        private void cbFiltersCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            Guna2ComboBox cb = (Guna2ComboBox)sender;
            this.ApplyFilter(_Filter, cb.Text, dtUsers.DefaultView, _Filter.ToString());
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            this.ApplyFilter(_Filter, txtFilter.Text, dtUsers.DefaultView, _Filter.ToString());
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (_Filter == enFilter.userID)
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        short? GetSelectedUserID()
        {
            if (dgvUsers.SelectedRows.Count == 0) return null;
            return short.Parse(dgvUsers.SelectedRows[0].Cells["userID"].Value.ToString());
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            short? UserID = GetSelectedUserID();
            if (UserID == null) return;
            frmUserInfo frm = new frmUserInfo(UserID.Value);
            frm.UnAuthorized += this.HandleUnAuthorizedAccess;
            frm.ShowDialog();

        }

        async private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddNewUser frm = new frmAddNewUser(HandleUnAuthorizedAccess);
            frm.ShowDialog();

            await LoadFormAsync();
        }

        async override protected void OnShownEvent(object sender, EventArgs e)
        {
            base.OnShownEvent(sender, e);
            if (HasPermission)
                await LoadFormAsync();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

            int? UserID = GetSelectedUserID();
            if (UserID == null) return;

            if (UserID == Settings.DTO.userID)
            {
                activeUserToolStripMenuItem.Enabled = false;
                diactiveUserToolStripMenuItem.Enabled = false;
                return;
            }

            bool IsActive = bool.Parse(dgvUsers.SelectedRows[0].Cells["isActive"].Value.ToString());
            activeUserToolStripMenuItem.Enabled = !IsActive;
            diactiveUserToolStripMenuItem.Enabled = IsActive;

        }

        private async void activeUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            short? UserID = GetSelectedUserID();
            if (UserID == null) return;
            ToolStripMenuItem tsmi = sender as ToolStripMenuItem    ;


            bool Activate = tsmi.Tag.ToString() == "1";
            var Response = clsUser.UpdateUserActivation(UserID.Value, Activate);

            switch (await Response)
            {
                case HttpStatusCode.Unauthorized:
                    MessageBox.Show("Session ended , return to login screen");
                    HandleUnAuthorizedAccess(); break;
                case HttpStatusCode.Forbidden:
                    MessageBox.Show("You dont have permission to do this action!");
                    break;
                case HttpStatusCode.NotFound:
                    MessageBox.Show("user not found!");
                    break;
                case HttpStatusCode.OK:
                    MessageBox.Show("User updated successfully");
                    dgvUsers.SelectedRows[0].Cells["isActive"].Value = Activate;
                    break;
            }

        }

        
    }
}
