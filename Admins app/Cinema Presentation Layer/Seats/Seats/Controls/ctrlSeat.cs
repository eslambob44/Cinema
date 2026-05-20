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

    
    public partial class ctrlSeat : clsBaseControl
    {

        public class OnSeatSelectionEventArgs
        {
            public bool IsSelected { get; set; }
            public SeatDTO Seat { get; set; }
        }

        public event EventHandler<OnSeatSelectionEventArgs> OnSeatSelection;

        public SeatDTO Seat { get; private set; }

        public bool SelectionEnabled
        {
            set
            {
                if(value)
                {
                    this.Click += OnMouseClick;
                    lblSeatName.Click += OnMouseClick;
                    this.MouseEnter += OnMouseEnter;
                    lblSeatName.MouseEnter += OnMouseEnter;
                    this.MouseLeave += OnMouseLeave;
                    lblSeatName.MouseLeave += OnMouseLeave;
                }
                else
                {
                    this.Click -= OnMouseClick;
                    lblSeatName.Click -= OnMouseClick;
                    this.MouseEnter -= OnMouseEnter;
                    lblSeatName.MouseEnter -= OnMouseEnter;
                    this.MouseLeave -= OnMouseLeave;
                    lblSeatName.MouseLeave -= OnMouseLeave;
                }
            }
        }


        public bool LoadSeat(SeatDTO Seat) 
        {
            this.Seat = Seat;
            if(Seat == null)
            {
                lblSeatName.Text = "??";
                return false;
            }
            else
            {
                lblSeatName.Text = Seat.SeatName;
                SeatStatus = (Seat.IsLocked != (byte) SeatDTO.enIsLocked.Available) 
                    ? enSeatStatus.Locked : enSeatStatus.Normal;
                return true;
            }
        
        }


        
        public enum enSeatStatus { Normal, Selected, Locked }
        private enSeatStatus _SeatStatus = enSeatStatus.Normal;
        public enSeatStatus SeatStatus
        {
            get { return _SeatStatus; }
            set
            {
                _SeatStatus = value;
                switch (value)
                {
                    case enSeatStatus.Normal:
                        this.BackColor = Color.White;
                        break;
                    case enSeatStatus.Selected:
                        this.BackColor = Color.Green;
                        break;
                    case enSeatStatus.Locked:
                        this.BackColor = Color.Gray;
                        break;
                }
            }
        }



        void OnMouseClick(object sender, EventArgs e)
        {
            if (SeatStatus == enSeatStatus.Locked) return;
            else SeatStatus = (SeatStatus == enSeatStatus.Selected) ? enSeatStatus.Normal : enSeatStatus.Selected;
            OnMouseEnter(sender,e);
            OnSeatSelection?.Invoke(this, 
                new OnSeatSelectionEventArgs 
                {
                    IsSelected = (SeatStatus == enSeatStatus.Selected), 
                    Seat = Seat 
                });
        }


        public ctrlSeat()
        {
            InitializeComponent();
            SelectionEnabled = true;
            this.SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, true);
        }

      

        private void OnMouseLeave(object sender, EventArgs e)
        {
            switch (SeatStatus)
            {
                case enSeatStatus.Normal:
                    this.BackColor = Color.White;
                    break;
                case enSeatStatus.Selected:
                    this.BackColor = Color.Green;
                    break;
            }
        }

        private void OnMouseEnter(object sender, EventArgs e)
        {
            switch(SeatStatus)
            {
                case enSeatStatus.Normal:
                    this.BackColor = Color.LightGray;
                    break;
                case enSeatStatus.Selected:
                    this.BackColor = Color.DarkGreen;
                    break;
            }
        }
    }
}
