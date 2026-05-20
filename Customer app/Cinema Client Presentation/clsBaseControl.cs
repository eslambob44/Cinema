using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Client_Presentation
{
    public class clsBaseControl : UserControl
    {

        public clsBaseControl()
        {
           
            this.Font = new Font("Segoe UI", 12);
            this.BackColor = Color.White;
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
        }

    }
}
