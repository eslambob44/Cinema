using CenimaApiLayer;
using CenimaApiLayer.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Presentation_Layer.Email
{
    public partial class frmEmailVerificationCode : clsBaseForm
    {
        public frmEmailVerificationCode(string Email, Func<int, Task<bool>> onVerificationCodeEntered  )
        {
            InitializeComponent();
            email = Email;
            this.onVerificationCodeEntered = onVerificationCodeEntered;
        }

        private readonly string email;
        public Func<int,Task<bool>> onVerificationCodeEntered;

        private void txtUserName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) )
            {
                e.Handled = true;
            }
        }

        async private void frmEmailVerificationCode_Load(object sender, EventArgs e)
        {
            if(!EmailService.ValidateEmailRegex(email))
            {
                MessageBox.Show("Email structure is invalid!");
                this.Close();
            }
            else if(onVerificationCodeEntered == null)
            {
                MessageBox.Show("دخلى الديليجيشن يعم");
                this.Close();
            }
            else
            {
                lblEmail.Text = "For email: " + email;
                await clsUser.ValidateEmail(email);
            }
        }



        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtVerificationCode.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtVerificationCode, "Verification code cannot be empty!");
            }
            else
            {
                e.Cancel=false;
                errorProvider1.SetError(txtVerificationCode, "");
            }
        }

        async private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            

            if (await this.onVerificationCodeEntered?.Invoke(int.Parse(txtVerificationCode.Text)))
            {
                this.Close();
            }
        }
    }
}
