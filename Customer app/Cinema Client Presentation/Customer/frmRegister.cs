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
    public partial class frmRegister : clsBaseForm
    {
        public frmRegister()
        {
            InitializeComponent();
            dtpBirthDate.MaxDate = DateTime.Now;
        }

        private void llblSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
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

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "User name cannot be empty!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, "");
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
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

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            var result = clsCustomer.CheckPassword(txtPassword.Text);
            if (result.StatusCode == System.Net.HttpStatusCode.BadRequest)
                errorProvider1.SetError(txtPassword, string.Join("\n", result.Messages));

            else
                errorProvider1.SetError(txtPassword, "");
        }

        private async void btnContinue_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;


            CustomerRegisterDTO dto = new CustomerRegisterDTO()
            {
                dateOfBirthField = dtpBirthDate.Value,
                email = txtEmail.Text,
                userName = txtUserName.Text,
                password = txtPassword.Text
            };
            var Result = await clsCustomer.Register(dto);
            if(Result.StatusCode == System.Net.HttpStatusCode.Created)
            {
                MessageBox.Show("Register succeeded, email confirmation code send to your email");
                this.Close();
            }
            else
            {
                MessageBox.Show(string.Join("\n", Result.Messages));
            }
        }
    }
}
