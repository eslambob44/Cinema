using API_Layer.API_Calls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Client_Presentation.Movies
{
    public class frmCancelBooking : clsBaseForm
    {
        private Guna.UI2.WinForms.Guna2Button btnSendEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtToken;
        private System.Windows.Forms.Label lblSubHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.ComponentModel.IContainer components;
        private Controls.ctrlMovieInfo ctrlMovieInfo1;
        private readonly FullMovieBookingDTO booking;
        public Action<FullMovieBookingDTO> onCancelBooking;

        public frmCancelBooking(FullMovieBookingDTO Booking)
        {
            booking = Booking;
            FullRefund = Booking.Booking.Status == MovieBookingDTO.enStatus.Stopped;
            InitializeComponent();
        }

        bool FullRefund;
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ctrlMovieInfo1 = new Cinema_Client_Presentation.Movies.Controls.ctrlMovieInfo();
            this.btnSendEmail = new Guna.UI2.WinForms.Guna2Button();
            this.txtToken = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSubHeader = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // ctrlMovieInfo1
            // 
            this.ctrlMovieInfo1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlMovieInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlMovieInfo1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ctrlMovieInfo1.IsFavorite = false;
            this.ctrlMovieInfo1.Location = new System.Drawing.Point(0, 64);
            this.ctrlMovieInfo1.Name = "ctrlMovieInfo1";
            this.ctrlMovieInfo1.Size = new System.Drawing.Size(970, 416);
            this.ctrlMovieInfo1.TabIndex = 0;
            // 
            // btnSendEmail
            // 
            this.btnSendEmail.AutoRoundedCorners = true;
            this.btnSendEmail.BorderRadius = 21;
            this.btnSendEmail.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSendEmail.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSendEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSendEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSendEmail.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.btnSendEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSendEmail.ForeColor = System.Drawing.Color.White;
            this.btnSendEmail.Location = new System.Drawing.Point(391, 598);
            this.btnSendEmail.Name = "btnSendEmail";
            this.btnSendEmail.Size = new System.Drawing.Size(180, 45);
            this.btnSendEmail.TabIndex = 9;
            this.btnSendEmail.Text = "Continue->";
            this.btnSendEmail.Click += new System.EventHandler(this.btnSendEmail_Click);
            // 
            // txtToken
            // 
            this.txtToken.AutoRoundedCorners = true;
            this.txtToken.BorderRadius = 18;
            this.txtToken.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtToken.DefaultText = "";
            this.txtToken.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtToken.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtToken.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtToken.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtToken.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtToken.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtToken.ForeColor = System.Drawing.Color.Black;
            this.txtToken.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtToken.Location = new System.Drawing.Point(319, 553);
            this.txtToken.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtToken.Name = "txtToken";
            this.txtToken.PasswordChar = '●';
            this.txtToken.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtToken.PlaceholderText = "Enter the token";
            this.txtToken.SelectedText = "";
            this.txtToken.Size = new System.Drawing.Size(325, 38);
            this.txtToken.TabIndex = 10;
            this.txtToken.Validating += new System.ComponentModel.CancelEventHandler(this.txtToken_Validating);
            // 
            // lblSubHeader
            // 
            this.lblSubHeader.AutoSize = true;
            this.lblSubHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubHeader.ForeColor = System.Drawing.Color.Gray;
            this.lblSubHeader.Location = new System.Drawing.Point(260, 508);
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.Size = new System.Drawing.Size(442, 21);
            this.lblSubHeader.TabIndex = 11;
            this.lblSubHeader.Text = "Welcome! Please enter the token that sended to your email";
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.Location = new System.Drawing.Point(382, 9);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(206, 37);
            this.lblHeader.TabIndex = 12;
            this.lblHeader.Text = "Cancel Booking";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmCancelBooking
            // 
            this.ClientSize = new System.Drawing.Size(982, 680);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.btnSendEmail);
            this.Controls.Add(this.txtToken);
            this.Controls.Add(this.lblSubHeader);
            this.Controls.Add(this.ctrlMovieInfo1);
            this.Name = "frmCancelBooking";
            this.Load += new System.EventHandler(this.frmCancelBooking_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void txtToken_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtToken.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtToken, "can't enter empty token");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtToken, "");
            }
        }

        private async void btnSendEmail_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            var Result = await clsMovieBooking.CancelBooking(booking.Booking.Id, txtToken.Text,FullRefund);
            if (Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("booking canceled successfully");
                onCancelBooking?.Invoke(booking);
                this.Close();
            }
            else
            {
                MessageBox.Show(string.Join("\n", Result.Messages));
            }
        }

        async private void frmCancelBooking_Load(object sender, EventArgs e)
        {
            
            var Result = await clsMovieBooking.GetCancellationToken(booking.Booking.Id,FullRefund);
            if(Result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show(string.Join("\n", Result.Messages));
                this.Close();
            }
            ctrlMovieInfo1.LoadMovie(booking.Movie);
        }
    }
}
