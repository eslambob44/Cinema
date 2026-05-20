using API_Layer.API_Calls;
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

namespace Cinema_Client_Presentation.Customer
{
    public partial class frmChangePassword : clsBaseForm
    {
        public frmChangePassword()
        {
            InitializeComponent();
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if(!string.IsNullOrEmpty(txtNewPassword.Text)
                && txtNewPassword.Text != txtConfirmPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Passwords don't match.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, "");
            }
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

            Guna2TextBox txtPassword = sender as Guna2TextBox;
            var result = clsCustomer.CheckPassword(txtPassword.Text);
            if (result.StatusCode == System.Net.HttpStatusCode.BadRequest)
                errorProvider1.SetError(txtPassword, string.Join("\n", result.Messages));

            else
                errorProvider1.SetError(txtPassword, "");



        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            Guna2TextBox txtPassword = sender as Guna2TextBox;
            var result = clsCustomer.CheckPassword(txtPassword.Text);
            if (result.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, string.Join("\n", result.Messages));
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "");

            }
        }

        async private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            var Result = await clsCustomer.ChangePassword(txtOldPassword.Text,
                txtNewPassword.Text);
            if(Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("Password changed successfully!");
            }
            else
            {
                MessageBox.Show(string.Join("\n", Result.Messages));
            }
        }

        
    }
}
