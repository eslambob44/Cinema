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
    public partial class frmVerifyEmail : clsBaseForm
    {

        public Action<string> AfterValidation;

        public frmVerifyEmail(Action<string> afterValidation)
        {
            InitializeComponent();
            AfterValidation = afterValidation;
        }

        async private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if(!EmailService.ValidateEmailRegex(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Email signature not right");
            }
            else if(!( await clsUser.IsEmailUsedBefore(txtEmail.Text)).IsEmailUsedBefore)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "there is no user linked to this email!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
            }
        }

        async private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren()) return;

            if(await clsUser.ValidateEmail(txtEmail.Text))
            {
                AfterValidation?.Invoke(txtEmail.Text);
                this.Close();
            } 
        }
    }
}
