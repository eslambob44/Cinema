using Cenima_API_Later;
using Cenima_API_Later.Services;
using Cinema_Presentation_Layer.Movies;
using Cinema_Presentation_Layer.Reports.Controls;
using Cinema_Presentation_Layer.Seats.Seats;
using Cinema_Presentation_Layer.Seats.SeatTypes;
using Cinema_Presentation_Layer.User;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Cinema_Presentation_Layer
{
    public partial class frmMain : clsBaseForm
    {
        public frmMain()
        {
            InitializeComponent();
        }

        int Page;

        async private void LoadReport()
        {
            var Result = await clsMovieBooking.GetCinemaReport();
            if (Result.statusCode == System.Net.HttpStatusCode.OK)
            {
                lblActiveShows.Text = Result.Report.activeShows.ToString();
                lblTotalBookings.Text = Result.Report.totalBookings.ToString();
                lblTotalRevenue.Text = Result.Report.totalRevenue.ToString() + "$";
                lblTotalUsers.Text = Result.Report.totalUsers.ToString();
            }
            else
            {
                pnlAdminDashboard.Enabled = false;
            }
        }

        async private void LoadTickets(enDatePart DatePart = enDatePart.Year 
            , string MovieName =null , int Page = 1)
        {
            flowLayoutPanel1.Controls.Clear();
            var Result = await clsMovieBooking.GetTicketReport(DatePart,MovieName, Page);
            if(Result.statuscode == System.Net.HttpStatusCode.OK)
            {
                foreach(var Ticket in Result.Ticket.Results)
                {
                    ctrlTicketReport ctrl = new ctrlTicketReport();
                    ctrl.LoadTicket(Ticket);
                    flowLayoutPanel1.Controls.Add(ctrl);
                    
                }
                Page = Result.Ticket.Page; 
                    lblPages.Text = $"Page {Page} from {Result.Ticket.TotalPages}";
                btnPrev.Enabled = Result.Ticket.Page > 1;
                btnNext.Enabled = Result.Ticket.TotalPages > Page;

            }
            if(Result.statuscode == System.Net.HttpStatusCode.NoContent)
            {
                Page = 0;
                lblPages.Text = $"Page 0 from 0";
                btnPrev.Enabled = false ;
                btnNext.Enabled = false;
            }
        }
        async private void frmMain_Load(object sender, EventArgs e)
        {
             LoadReport();
            LoadTickets();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageUsers frm = new frmManageUsers(this.Close);

            frm.ShowDialog();
            LoadReport();

        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo();
            frm.UnAuthorized = this.Close;

            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Tokens.DeleteTokens();
            this.Close();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            frm.ShowDialog();
            LoadReport();
        }

        private void scheduleMovieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmscheduleMovie frm = new frmscheduleMovie(this.Close);
            


            frm.ShowDialog();
            LoadReport();
        }

        private void manageDiscountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageDiscounts frm = new frmManageDiscounts(this.Close);

            frm.ShowDialog();
            LoadReport();
        }

        private void seatTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageSeatTypes frm = new frmManageSeatTypes(this.Close);

            frm.ShowDialog();
            LoadReport();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            Page--;
            LoadTickets((enDatePart)cbDatePart.SelectedIndex, txtMovieName.Text, Page);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Page--;
            LoadTickets((enDatePart)cbDatePart.SelectedIndex, txtMovieName.Text, Page);
        }

        private void cbDatePart_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTickets((enDatePart)cbDatePart.SelectedIndex,txtMovieName.Text);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            LoadTickets((enDatePart)cbDatePart.SelectedIndex, txtMovieName.Text,1);
        }

        private void manageSeatsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageSeats frm = new frmManageSeats();
            frm.ShowDialog();
        }
    }
}
