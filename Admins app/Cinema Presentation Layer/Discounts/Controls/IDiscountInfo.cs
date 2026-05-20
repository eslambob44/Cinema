using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Presentation_Layer.Movies.Controls.Discounts
{
    abstract public partial class IDiscountInfo : UserControl
    {

        abstract public Task<bool> Find(int DiscountID);
        public IDiscountInfo()
        {
            InitializeComponent();
        }
    }
}
