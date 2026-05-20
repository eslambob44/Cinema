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
    public partial class frmLogin : clsBaseForm
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            var result = clsCustomer.CheckPassword(txtPassword.Text);
            if (result.StatusCode == System.Net.HttpStatusCode.BadRequest)
                errorProvider1.SetError(txtPassword, string.Join("\n", result.Messages));

            else
                errorProvider1.SetError(txtPassword, "");



        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                return;
            btnContinue.Enabled = false;
            panel1.Enabled = false;
            panel2.Enabled = false;
            var Result = await clsCustomer.Login(txtUserName.Text, txtPassword.Text);
            if (Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Settings.DTO = (await clsCustomer.GetCustomer()).Result;
                Settings.Role = "Customer";
                frmMain frm = new frmMain();
                frm.OnLoginFormClose += this.Dispose;
                this.Visible = false;
                frm.ShowDialog();
                if (!this.IsDisposed)
                {
                    this.Visible = true;
                    btnContinue.Enabled = true;
                }
            }
            else
            {
                MessageBox.Show(string.Join("\n", Result.Messages), "error");
                btnContinue.Enabled = true;
                panel1.Enabled = true;
            }
            panel1.Enabled =true;
            panel2.Enabled = true;
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "User name cannot be empty");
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

        private void llblSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmRegister frm = new frmRegister();
            frm.ShowDialog();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmResetPassword frm = new frmResetPassword();
            frm.ShowDialog();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmResendConfirmationLink frm = new frmResendConfirmationLink();
            frm.ShowDialog();
        }

        async private void frmLogin_Load(object sender, EventArgs e)
        {
            panel1.Enabled = false;
            panel2.Enabled = false;
            var Result = await clsCustomer.GetCustomer();
            if(Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Settings.DTO = Result.Result;
                Settings.Role = "Customer";
                frmMain frm = new frmMain();
                frm.OnLoginFormClose += this.Dispose;

                this.Hide();
                frm.ShowDialog();
                if (!this.IsDisposed)

                    this.Visible = true;
            }
            panel1.Enabled = true;
            panel2.Enabled = true;
        }

       

        
    }
}
