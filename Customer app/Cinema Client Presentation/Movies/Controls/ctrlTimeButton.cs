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

namespace Cinema_Client_Presentation.Movies.Controls
{
    public partial class ctrlTimeButton : Guna2Button
    {
        public ctrlTimeButton()
        {
            InitializeComponent();
        }

        private DateTime _time;
        public DateTime Time
        {
            get { return _time; }
            set
            {
                this._time = value;
                this.Text = _time.ToString("hh:mm tt");
            }
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }
    }
}
