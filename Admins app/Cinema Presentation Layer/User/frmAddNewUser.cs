using Cenima_API_Later;
using CenimaApiLayer;
using CenimaApiLayer.Services;
using Cinema_Presentation_Layer.Email;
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

namespace Cinema_Presentation_Layer.User
{
    public partial class frmAddNewUser : clsBaseForm
    {
        public frmAddNewUser(Action UnAuthorized) : base("Admin")
        {
            this.UnAuthorized = UnAuthorized;
            InitializeComponent();

        }

        private void frmAddNewUser_Load(object sender, EventArgs e)
        {
            cbRoles.SelectedIndex = 0;
        }

        private async void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "This field cannot be empty");
            }
            if ((await clsUser.IsUserNameUsedBefore(txtUserName.Text)).IsUserNameUsedBefore)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "Username used before, Please choose another name");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, "");
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "This field cannot be empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "");
            }

        }

        private async void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "This field cannot be empty");
            }
            else if (!EmailService.ValidateEmailRegex(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "email structure is wrong");
            }
            else if ((await clsUser.IsEmailUsedBefore(txtEmail.Text)).IsEmailUsedBefore)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "This email is used before ,Use another email");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
            }
        }


        async Task<int?> GetRoleID()
        {
            var Response = await clsRole.GetRole(cbRoles.Text);
            if (Response.response == System.Net.HttpStatusCode.OK)
                return Response.DTO.RoleID;
            else if (Response.response == System.Net.HttpStatusCode.Unauthorized)
            {
                HandleUnAuthorizedAccess();
            }
            else if (Response.response == System.Net.HttpStatusCode.Forbidden)
            {
                HandleForbiddenAccess();
            }
            return null;
        }

        async private Task<bool> SaveUser(int Code)
        {
            int RoleID = (await GetRoleID()).Value;

            var Response = await clsUser.AddNewUser(new UserDTO
            {
                userName = txtUserName.Text,
                email = txtEmail.Text,
                isActive = chkIsActive.Checked,
                roleID = RoleID
            }, txtPassword.Text, Code);


            if (Response.ResponseCode == HttpStatusCode.Created)
            {
                lblUserID.Text = Response.DTO.userID.ToString();
                MessageBox.Show("User saved successfully");
                panel1.Enabled = false;
                return true;

            }
            else if (Response.ResponseCode == System.Net.HttpStatusCode.Unauthorized)
            {
                HandleUnAuthorizedAccess();
            }
            else if (Response.ResponseCode == System.Net.HttpStatusCode.Forbidden)
            {
                HandleForbiddenAccess();
            }
            return false;


        }

        

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if ( errorProvider1.GetError(txtUserName) != string.Empty || errorProvider1.GetError(txtEmail) != string.Empty|| !this.ValidateChildren())
            {
                MessageBox.Show("Some fields are invalid!","",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);    
                return; 
            }

            frmEmailVerificationCode frm = new frmEmailVerificationCode(txtEmail.Text, SaveUser);
            frm.ShowDialog();



        }
    }
}
