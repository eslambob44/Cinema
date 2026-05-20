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

namespace Cinema_Presentation_Layer.Seats.Seats.Controls
{
    public partial class ctrlSeatInfo : clsBaseControl
    {
        public ctrlSeatInfo()
        {
            InitializeComponent();
        }

        public SeatDTO Seat { get;private set; }
        private SeatTypeDTO _SeatType { get; set; }  

        async public Task<bool> Find(SeatDTO seat)
        {
            this.Seat = seat;
            if(seat == null)
            {
                LoadEmptyForm();
                return false;
            }
            else
            {
                await LoadForm();

                return true;
            }
        }

        async private Task LoadForm()
        {
            _SeatType = (await clsSeatTypes.GetSeatType(Seat.SeatType)).SeatType;
            lblSeatName.Text = Seat.SeatName;
            lblSeatType.Text = _SeatType.SeatType;
            lblSeatAvailability.Text = Seat.IsLockedEnum.ToString();
            
        }

        private void LoadEmptyForm()
        {
            lblSeatAvailability.Text = "??";
            lblSeatName.Text = "??";
            lblSeatType.Text = "??";

        }
    }
}
