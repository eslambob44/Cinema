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

namespace Cinema_Client_Presentation.Seats.Controls
{
    public partial class ctrlShowTimeSeatRow : clsBaseControl
    {
        public ctrlShowTimeSeatRow()
        {
            InitializeComponent();
        }

        public event EventHandler onClick;
        public ctrlShowTimeSeat GetSeat(short ID)
        {
            foreach(ctrlShowTimeSeat ctrl in flowLayoutPanel1.Controls)
            {
                if (ctrl.seat.SeatId == ID)
                    return ctrl;
            }
            return null;
        }

        public void LoadSeats(List<ShowTimeSeatDTO> Seats)
        {
            flowLayoutPanel1.Controls.Clear();
            foreach(var seat in Seats)
            {

                ctrlShowTimeSeat ctrl = new ctrlShowTimeSeat();
                ctrl.LoadSeat(seat);
                ctrl.onClick += onClickMethod;
                ctrl.BorderStyle = BorderStyle.FixedSingle;
                flowLayoutPanel1.Controls.Add(ctrl);
            }
        }

        private void onClickMethod(object sender, EventArgs e)
        {
            onClick?.Invoke(sender, e);
        }
    }
}
