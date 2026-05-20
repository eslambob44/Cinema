using Cenima_API_Later;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility;

namespace Cinema_Presentation_Layer.Reports.Controls
{
    internal class ctrlTicketReport : clsBaseControl
    {
        private System.Windows.Forms.Label lblMovieName;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblSeats;
        private System.Windows.Forms.PictureBox pictureBox1;

        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblMovieName = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblSeats = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(273, 176);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblMovieName
            // 
            this.lblMovieName.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMovieName.Location = new System.Drawing.Point(3, 179);
            this.lblMovieName.Name = "lblMovieName";
            this.lblMovieName.Size = new System.Drawing.Size(270, 61);
            this.lblMovieName.TabIndex = 1;
            this.lblMovieName.Text = "??";
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.Location = new System.Drawing.Point(3, 240);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(28, 25);
            this.lblAmount.TabIndex = 2;
            this.lblAmount.Text = "??";
            // 
            // lblSeats
            // 
            this.lblSeats.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeats.Location = new System.Drawing.Point(112, 240);
            this.lblSeats.Name = "lblSeats";
            this.lblSeats.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSeats.Size = new System.Drawing.Size(158, 51);
            this.lblSeats.TabIndex = 3;
            this.lblSeats.Text = "??";
            // 
            // ctrlTicketReport
            // 
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lblSeats);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblMovieName);
            this.Controls.Add(this.pictureBox1);
            this.Name = "ctrlTicketReport";
            this.Size = new System.Drawing.Size(273, 304);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        public ctrlTicketReport()
        {
            InitializeComponent();
        }
        public TicketReportDTO Ticket { get;private set; }
        public void LoadTicket(TicketReportDTO Ticket)
        {
            this.Ticket = Ticket; 
            if(Ticket == null)
            {
                LoadEmptyForm();
            }
            else
            {
                LoadTicket();
            }
        }

        async private Task LoadTicket()
        {
            Task<Image> DownloadImage = clsInternet.DownloadImageFromInternet(Ticket.posterPath);
            lblSeats.Text = Ticket.seats.ToString();
            lblMovieName.Text = Ticket.movieName.ToString();
            lblAmount.Text = Ticket.amount.ToString() + "$";
            pictureBox1.Image = await DownloadImage;
        }

        private void LoadEmptyForm()
        {
            pictureBox1.Image = null;
            lblAmount.Text = "??";
            lblMovieName.Text = "??";
            lblSeats.Text = "??";
            
        }
        
        

       
    }
}
