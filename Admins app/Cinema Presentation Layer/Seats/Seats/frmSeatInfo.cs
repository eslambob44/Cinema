using Cenima_API_Later;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Presentation_Layer.Seats.Seats
{
    public partial class frmSeatInfo : clsBaseForm
    {
        SeatDTO Seat;
        public frmSeatInfo(SeatDTO Seat)
        {
            InitializeComponent();
            this.Seat = Seat;
            
        }

        async private void frmSeatInfo_Load(object sender, EventArgs e)
        {
            await ctrlSeatInfo1.Find(Seat);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
