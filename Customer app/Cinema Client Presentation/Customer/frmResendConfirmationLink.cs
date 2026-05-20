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
    public partial class frmResendConfirmationLink : clsBaseForm
    {
        public frmResendConfirmationLink()
        {
            InitializeComponent();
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

        private async void btnContinue_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            var Result  = await clsCustomer.ResendConfirmationEmail(txtEmail.Text);
            if(Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("Link send successfully");
                this.Close();
            }
            else
            {
                MessageBox.Show(string.Join("\n", Result.Messages));
            }
        }
    }
}
