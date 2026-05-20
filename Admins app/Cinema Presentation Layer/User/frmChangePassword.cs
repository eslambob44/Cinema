using CenimaApiLayer;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Presentation_Layer.User
{
    public partial class frmChangePassword : clsBaseForm
    {
        public frmChangePassword()
        {
            InitializeComponent();
            
        }

        private async void frmChangePassword_Load(object sender, EventArgs e)
        {
            await ctrlUserInfo1.FindCurrentUser();
        }

        private void frmChangePassword_Validating(object sender, CancelEventArgs e)
        {
            
            if (string.IsNullOrEmpty(txtOldPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtOldPassword, "cannot be empty!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtOldPassword, "");
            }
        }

        private void txtConfirmNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if(txtConfirmNewPassword.Text != txtNewPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmNewPassword, "this password isn't the same!");
            }
            else
            {
                e.Cancel= false;
                errorProvider1.SetError(txtConfirmNewPassword, "");
            }
            
        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNewPassword, "cannot be empty!");
            }
            else if (txtOldPassword.Text == txtNewPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNewPassword, "New password cannot be old password!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNewPassword, "");
            }
        }

        async private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            if(await clsUser.ChangeUserPassword(txtOldPassword.Text, txtNewPassword.Text))
            {
                MessageBox.Show("Password changed successfully");
                btnChangePassword.Enabled = false;
            }
            else
            {
                MessageBox.Show("Error happened when changing password");
            }
        }

       
    }
}
