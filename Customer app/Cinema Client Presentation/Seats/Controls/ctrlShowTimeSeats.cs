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
    public partial class ctrlShowTimeSeats : clsBaseControl
    {

        public event EventHandler onClick;
        public ctrlShowTimeSeats()
        {
            InitializeComponent();
            foreach (ctrlShowTimeSeatRow c in this.Controls)
                c.onClick += AnyChild_Click;
        }

        public ctrlShowTimeSeat GetSeat(short ID , string Row)
        {
            ctrlShowTimeSeatRow ctrl = null;
            foreach(ctrlShowTimeSeatRow c in this.Controls)
            {
                if (Row[0] == c.Name[c.Name.Length-1] )
                {
                    ctrl = c;
                    break;
                }
            }
            if (ctrl == null) return null;
            else return ctrl.GetSeat(ID);
        }

        private void AnyChild_Click(object sender, EventArgs e)
        {
            onClick?.Invoke(sender, e); 
        }

        public void LoadSeats(List<ShowTimeSeatDTO> seats)
        {

            foreach (ctrlShowTimeSeatRow seat in this.Controls)
            {
                seat.LoadSeats(seats.Where(s => s.SeatRow == seat.Name[seat.Name.Length - 1]).ToList());
            }
        }
    }
}
