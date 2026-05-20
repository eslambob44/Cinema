using Cenima_API_Later;
using Cinema_Presentation_Layer.Seats.Seats.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static Cenima_API_Later.SeatDTO;

namespace Cinema_Presentation_Layer.Seats.Seats
{
    public partial class frmManageSeats : clsBaseForm
    {
        public frmManageSeats()
        {
            InitializeComponent();
        }
        HashSet<SeatDTO> BookedSeats = new HashSet<SeatDTO>();
        int Page = 1;
        int TotalPages = 0;

        private async void frmManageSeats_Load(object sender, EventArgs e)
        {
            CenterControlAbove();
            List<SeatDTO> Seats = (await clsSeat.ListSeats()).Seats;


            foreach (var flp in this.Controls.OfType<FlowLayoutPanel>())

            {
                string Name = flp.Name.Remove(flp.Name.IndexOf("flp"), 3);
                List<SeatDTO> RowSeats = Seats.Where(s => s.SeatName.Contains(Name)).ToList();
                foreach (var Seat in RowSeats)
                {
                    ctrlSeat Seatctrl = new ctrlSeat();
                    Seatctrl.LoadSeat(Seat);
                    Seatctrl.OnSeatSelection += OnSeatSelection;
                    Seatctrl.SelectionEnabled = false;
                    Seatctrl.Cursor = Cursors.Hand;
                    Seatctrl.ContextMenuStrip = contextMenuStrip1;
                    flp.Controls.Add(Seatctrl);
                }
            }



        }

        private void CenterControlAbove()
        {
            // Calculate the horizontal center between the two controls
            int centerX = (flpC.Left + flpE.Right) / 2;

            // Position the upper control centered at that point
            flpB.Left = centerX - (flpB.Width / 2);
            flpA.Left = centerX - (flpA.Width / 2);

        }

        private void OnSeatSelection(object sender, ctrlSeat.OnSeatSelectionEventArgs e)
        {
            if (e.IsSelected)

                BookedSeats.Add(e.Seat);
            else BookedSeats.Remove(e.Seat);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            ctrlSeat Seat = (sender as ContextMenuStrip).SourceControl as ctrlSeat;

            UnlockSeatToolStripMenuItem.Enabled = true;
            lockSeatForMaintinanceToolStripMenuItem.Enabled = true;
            lockSeatForRepairToolStripMenuItem.Enabled= true;


            enIsLocked IsLocked = Seat.Seat.IsLockedEnum;
            switch (IsLocked)
            {
                case enIsLocked.Available:
                        UnlockSeatToolStripMenuItem.Enabled= false; break;
                case enIsLocked.LockedForMaintinance:
                    lockSeatForMaintinanceToolStripMenuItem.Enabled= false; break;
                case enIsLocked.LockedForRepair:
                    lockSeatForRepairToolStripMenuItem.Enabled= false; break;
            }
        }

        private void HandleSeatUpdateAvilabilityResults(HttpStatusCode code)
        {
             if (code == HttpStatusCode.Unauthorized) HandleUnAuthorizedAccess();
            else if (code == HttpStatusCode.Forbidden) HandleForbiddenAccess();
            else if (code == HttpStatusCode.NotFound) MessageBox.Show("cannot find seat");
            else if (code == HttpStatusCode.BadRequest) MessageBox.Show("cannot update seat availability");
        }

       async private Task<bool> UpdateSeatAvilability(ctrlSeat SeatCtrl , enIsLocked IsLocked)
        {
            SeatDTO Seat = SeatCtrl.Seat;
            if (Seat == null) return false ;

            var Response = await clsSeat.UpdateSeatAvailability(Seat.SeatID, IsLocked);

            if (Response != HttpStatusCode.OK)
            {
                
                HandleSeatUpdateAvilabilityResults(Response);
                return false;
            }
            Seat.IsLockedEnum = IsLocked;
            return true;
        }

        async private void UnlockSeatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ctrlSeat SeatCtrl = ((sender as ToolStripItem).Owner as ContextMenuStrip).SourceControl as ctrlSeat;

            bool IsUpdated = await UpdateSeatAvilability(SeatCtrl, enIsLocked.Available);
            if (IsUpdated)
            {
                MessageBox.Show("Seat now is available");
                SeatCtrl.SeatStatus = ctrlSeat.enSeatStatus.Normal;
            }

        }

        private async void lockSeatForMaintinanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ctrlSeat SeatCtrl = ((sender as ToolStripItem).Owner as ContextMenuStrip).SourceControl as ctrlSeat;
            bool IsUpdated = await UpdateSeatAvilability(SeatCtrl, enIsLocked.LockedForMaintinance);
            if (IsUpdated)
            {
                MessageBox.Show("Seat now is locked");
                SeatCtrl.SeatStatus = ctrlSeat.enSeatStatus.Locked;
            }
        }

        async private void lockSeatForRepairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ctrlSeat SeatCtrl = ((sender as ToolStripItem).Owner as ContextMenuStrip).SourceControl as ctrlSeat;
            bool IsUpdated = await UpdateSeatAvilability(SeatCtrl, enIsLocked.LockedForRepair);
            if (IsUpdated)
            {
                MessageBox.Show("Seat now is locked");
                SeatCtrl.SeatStatus = ctrlSeat.enSeatStatus.Locked;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ctrlSeat SeatCtrl = ((sender as ToolStripItem).Owner as ContextMenuStrip).SourceControl as ctrlSeat;
            frmSeatInfo frm = new frmSeatInfo(SeatCtrl.Seat);
            frm.ShowDialog();
        }
    }
}
