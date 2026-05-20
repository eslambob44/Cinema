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
    public partial class ctrlShowTimeSeat : clsBaseControl
    {


        public ShowTimeSeatDTO seat { get;private set; }
        public bool IsBooked
        {
            get { return BackColor == Color.DarkRed; }
            set
            {
                if (value) Book();
                else UnBook();
            }
        }

        public ctrlShowTimeSeat()
        {
            InitializeComponent();
            foreach (Control c in this.Controls)
                c.Click += AnyChild_Click;
        }

        private void AnyChild_Click(object sender, EventArgs e)
        {
            this.onClick?.Invoke(this, e);
        }

        public event EventHandler onClick;


        public void LoadSeat(ShowTimeSeatDTO Seat)
        {
            this.seat = Seat;
            if(seat == null)
            {
                LoadEmptyControl();
            }
            else
            {
                LoadSeatControl();
            }
        }

        private void LoadSeatControl()
        {
            lblSeat.Text = seat.SeatRow.ToString() + seat.SeatNumber;
            if (seat.Status != ShowTimeSeatDTO.enStatus.Available)
                this.Enabled = false;
        }

        private void LoadEmptyControl()
        {
            lblSeat.Text = "??";
            this.Enabled = true;
        }

        private void Book()
        {
            this.BackColor = Color.DarkRed;
            this.ForeColor = Color.White;
        }

        private void UnBook()
        {
            this.BackColor = Color.White;
            this.ForeColor = Color.Black;
        }
    }
}
