using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Cinema_Client_Presentation.Customer
{
    public partial class frmManageAccount : clsBaseForm
    {

        Color mainButtonColor = Color.FromArgb(244, 244, 244);
        Color PressedButtonColor;


        Form frm = new Form();
        public frmManageAccount()
        {
            InitializeComponent();
            PressedButtonColor = btnProfile.HoverState.FillColor;
            btnProfile.PerformClick();
        }

        private void btnSecurity_Click(object sender, EventArgs e)
        {
            if (frm.GetType() == typeof(frmChangePassword)) return; 
            btnSecurity.BackColor = PressedButtonColor;
            btnProfile.BackColor = mainButtonColor;

            OpenForm(new frmChangePassword());
        }

        void OpenForm(Form frm)
        {

            this.frm.Close();
            this.frm = frm;
            this.frm.MdiParent = this;
            this.frm.Dock = DockStyle.Fill;
            this.frm.Show();
        }
        private void btnProfile_Click(object sender, EventArgs e)
        {
            if (frm.GetType() == typeof(frmProfileDetailes)) return; 

            btnSecurity.BackColor = mainButtonColor;
            btnProfile.BackColor = PressedButtonColor;

            OpenForm(new frmProfileDetailes());
        }
    }
}
