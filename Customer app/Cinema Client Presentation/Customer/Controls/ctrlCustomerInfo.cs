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
    public partial class ctrlCustomerInfo : clsBaseControl
    {
        public ctrlCustomerInfo()
        {
            InitializeComponent();
        }


        public CustomerDTO customer { get;private set; }
        public void LoadCustomer()
        {
            if(Settings.DTO==null)
            {
                lblEmail.Text = "??";
                lblUserName.Text = "??";
            }
            else
            {
                lblEmail.Text = Settings.DTO.email;
                lblUserName.Text = Settings.DTO.userName;
            }
        }
    }
}
