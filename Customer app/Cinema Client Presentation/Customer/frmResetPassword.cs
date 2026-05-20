using API_Layer.API_Calls;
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
    public partial class frmResetPassword : clsBaseForm
    {

        enMode _mode;
        string Email;
        public frmResetPassword()
        {
            InitializeComponent();
            _mode = enMode.EnterEmail;
            ChangeMode(enMode.EnterEmail);
        }

        enum enMode { EnterEmail, EnterPassword }

        void ChangeMode(enMode mode)
        {
            _mode = mode;

            bool IsEmailMode = mode == enMode.EnterEmail;
            switch (_mode)
            {
                case enMode.EnterEmail:
                    lblSubHeader.Text =
                        "Welcome! Please enter your email to send the reset password code";
                    this.Size = new Size(545, 281);
                    break;
                case enMode.EnterPassword:
                    lblSubHeader.Text =
                    "Welcome! Please enter your new password";
                    this.Size = new Size(545, 428);
                    break;
            }

            panel1.Visible = !IsEmailMode;
            txtEmail.Visible = IsEmailMode;
            txtPassword.Visible = !IsEmailMode;
            txtCode.Visible = !IsEmailMode;
            lblEmail.Visible = IsEmailMode;
            lblNewPassword.Visible = !IsEmailMode;
            lblCode.Visible = !IsEmailMode;
            btnSendEmail.Visible = IsEmailMode;
            btnResetPassword.Visible = !IsEmailMode;
        }

        private  void txtEmail_Validating(object sender, CancelEventArgs e)
        {

            if (!txtEmail.Visible)
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
                return;
            }
            if (!clsCustomer.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Enter valid email!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
            }

        }

        async private void btnSendEmail_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            btnSendEmail.Enabled = false;
            var Result = await clsCustomer.SendResetPasswordCode(txtEmail.Text);
            if (Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("Reset password code sendded to your email");
                Email = txtEmail.Text;
                ChangeMode(enMode.EnterPassword);

            }
            else
            {
                btnSendEmail.Enabled = true;
                MessageBox.Show(string.Join("\n", Result.Messages));
            }
        }

        async private void llblSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var Result = await clsCustomer.SendResetPasswordCode(txtEmail.Text);

            if(Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                if (Result.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    MessageBox.Show("Reset password code sendded to your email");
                }
                else
                {
                    MessageBox.Show(string.Join("\n", Result.Messages));
                }
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            var result = clsCustomer.CheckPassword(txtPassword.Text);
            if (result.StatusCode == System.Net.HttpStatusCode.BadRequest && txtPassword.Visible)
                errorProvider1.SetError(txtPassword, string.Join("\n", result.Messages));

            else
                errorProvider1.SetError(txtPassword, "");
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (!txtPassword.Visible)
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "");
                return;
            }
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

        private void txtCode_Validating(object sender, CancelEventArgs e)
        {
            if (!txtCode.Visible)
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCode, "");
                return;
            }
             if (string.IsNullOrEmpty(txtCode.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCode, "Reset code cannot be empty!");
            }
            else
            {
                e.Cancel= false;
                errorProvider1.SetError(txtCode, "");
            }
        }

        private async void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            var Result = await clsCustomer.ResetPassword
                (Email,txtCode.Text,txtPassword.Text);

            if(Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("Password changed successfully");
                this.Close();
            }
            else
            {
                MessageBox.Show(string.Join("\n", Result.Messages));
            }
        }
    }
}
