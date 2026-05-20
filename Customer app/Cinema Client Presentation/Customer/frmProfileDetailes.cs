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
    public partial class frmProfileDetailes : clsBaseForm
    {
        public frmProfileDetailes()
        {
            InitializeComponent();
        }

        private void frmProfileDetailes_Load(object sender, EventArgs e)
        {
            ctrlCustomerInfo1.LoadCustomer();
        }
    }
}
