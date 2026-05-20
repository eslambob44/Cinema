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
using static Cinema_Presentation_Layer.Seats.Seats.Controls.ctrlSeat;

namespace Cinema_Presentation_Layer.Seats.Seats.Controls
{
    public partial class ctrlSeatRow : clsBaseControl
    {
        public ctrlSeatRow()
        {
            InitializeComponent();
        }

        public event EventHandler<OnSeatSelectionChangedEventArgs> OnSeatSelectionChanged;
        public class OnSeatSelectionChangedEventArgs
        {
            public bool IsAdded { get; set; }
            public SeatDTO Seat { get; set; }
        }

        public HashSet<SeatDTO> SelectedSeats { get; private set; } = new HashSet<SeatDTO>();

        public void OnSeatSelection(object sender, OnSeatSelectionEventArgs e)
        {
            bool IsAdded = e.IsSelected;
            if (IsAdded)
            {
                SelectedSeats.Add(e.Seat);
            }
            else
            {
                SelectedSeats.Remove(e.Seat);
            }
            this.OnSeatSelectionChanged?.Invoke(sender,
                    new OnSeatSelectionChangedEventArgs
                    {
                        IsAdded = IsAdded,
                        Seat = e.Seat
                    });




        }

        public void LoadRow(List<SeatDTO> SeatRow)
        {
            SeatRow = SeatRow.OrderBy(s => s.SeatRow).ThenBy(s => s.SeatNumber).ToList();
            foreach (var item in SeatRow)
            {
                ctrlSeat Seat = new ctrlSeat();
                Seat.LoadSeat(item);
                Seat.OnSeatSelection += OnSeatSelection;
                flowLayoutPanel1.Controls.Add(Seat);
            }
        }
    }
}
