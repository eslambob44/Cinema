using Cenima_API_Later.Services;
using CenimaApiLayer;
using Cinema_Presentation_Layer.Email;
using Cinema_Presentation_Layer.User;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Cinema_Presentation_Layer
{
    public partial class frmLogin : clsBaseForm
    {
        public frmLogin()
        {
            InitializeComponent();




        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            Guna2TextBox txt = sender as Guna2TextBox;
            if (string.IsNullOrEmpty(txt.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "This field cannot be empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txt, "");
            }
        }






        async private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some field are empty!", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            string UserName = txtUserName.Text;
            string Password = txtPassword.Text;
            HttpStatusCode response = await clsUser.Login(UserName, Password);
            if (response == HttpStatusCode.OK)
            {
                clsUser.ResponseUserDTO FullDTO = (await clsUser.GetCurrentUser()).DTO;
                Settings.DTO = FullDTO.DTO;
                Settings.Role = FullDTO.Role;
                LoadMainForm();
            }
            else if (response == HttpStatusCode.Unauthorized)
            {
                MessageBox.Show("Username or password is incorrect", "", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            else if (response == HttpStatusCode.BadRequest)
            {
                MessageBox.Show("This user is not active ,Please contact your admin", ""
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




        }

        private void LoadMainForm()
        {
            frmMain frm = new frmMain();
            this.Visible = false;
            frm.ShowDialog();
            this.Visible = true;
            if (new Tokens().GetTokens() != null) this.Close();
        }


        private void ForgetPassword(string email)
        {
            frmResetUserPassword frm = new frmResetUserPassword(email);
            frm.ShowDialog();
        }

        private void lblForgetPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmVerifyEmail frm = new frmVerifyEmail(null);
            frm.AfterValidation += ForgetPassword;
            frm.ShowDialog();
        }

        async private void frmLogin_Load(object sender, EventArgs e)
        {

            chkRememberMe.Checked = bool.Parse(Utility.clsRegistry.Read(ConfigurationManager.AppSettings["AppName"], "RememberMe", false.ToString()));
            if (chkRememberMe.Checked)
            {
                Tokens tokens = new Tokens().GetTokens();
                if (tokens != null)
                {
                    this.Enabled = false;
                    clsUser.ResponseUserDTO FullDTO = (await clsUser.GetCurrentUser()).DTO;

                    if (FullDTO != null)
                    {
                        Settings.DTO = FullDTO.DTO;
                        Settings.Role = FullDTO.Role;
                        LoadMainForm();
                    }
                    this.Enabled = true;
                }
            }
        }

        private void chkRememberMe_CheckedChanged(object sender, EventArgs e)
        {
            Utility.clsRegistry.Write(ConfigurationManager.AppSettings["AppName"], "RememberMe", chkRememberMe.Checked.ToString());
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            bool RememberMe = bool.Parse(Utility.clsRegistry.Read(ConfigurationManager.AppSettings["AppName"], "RememberMe", false.ToString()));

            if (!RememberMe)
            {
                Tokens.DeleteTokens();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
