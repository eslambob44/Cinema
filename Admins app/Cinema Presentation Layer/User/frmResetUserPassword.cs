using CenimaApiLayer;
using Cinema_Presentation_Layer.Email;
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
    public partial class frmResetUserPassword : clsBaseForm
    {
        public frmResetUserPassword(string Email)
        {
            InitializeComponent();
            this.Email = Email;
            lblEmail.Text += Email;
        }

        public string Email { get; }

       async private void lblResendCode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(!timer1.Enabled)
            {
                await clsUser.ValidateEmail(Email);
                lblResendCode.Enabled = false;
                lblRemainingTime.Visible = true;
                timer1.Enabled = true;
                return;
            }

        }


        TimeSpan tp = TimeSpan.Zero;
        private void timer1_Tick(object sender, EventArgs e)
        {
            tp = tp.Add(new TimeSpan(0, 0, 1));
            lblRemainingTime.Text = tp.ToString(@"mm\:ss");
            if(tp.Seconds == 3*60)
            {
                timer1.Enabled = false;
                tp = TimeSpan.Zero ;
                lblResendCode.Enabled = true;
                lblRemainingTime.Visible = false;
            }
        }

        private void txtVerificationCode_Validating(object sender, CancelEventArgs e)
        {
            Guna2TextBox txt = sender as Guna2TextBox;
            if (string.IsNullOrEmpty(txt.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "this field cannot be empty!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txt, "");
            }
        }

        private void txtVerificationCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) )
            {
                e.Handled = true;
            }
        }

        private async void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            bool IsChanged = await clsUser.ChangeUserPassword(Email,int.Parse( txtVerificationCode.Text), txtPassword.Text);

            if (IsChanged)
            {
                MessageBox.Show("Password changed successfully","",
                    MessageBoxButtons.OK,MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show( "Verification code is wrong","Invalid code",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
