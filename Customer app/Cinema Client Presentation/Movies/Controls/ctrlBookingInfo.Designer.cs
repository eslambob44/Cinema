namespace Cinema_Client_Presentation.Movies.Controls
{
    partial class ctrlBookingInfo
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblMovieName = new System.Windows.Forms.Label();
            this.lblShowTimeStart = new System.Windows.Forms.Label();
            this.lblDurationTime = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblSeats = new System.Windows.Forms.Label();
            this.lblNumberOfTickets = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblStatusPending = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(180, 116);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblMovieName
            // 
            this.lblMovieName.AutoSize = true;
            this.lblMovieName.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblMovieName.Location = new System.Drawing.Point(189, 3);
            this.lblMovieName.Name = "lblMovieName";
            this.lblMovieName.Size = new System.Drawing.Size(28, 25);
            this.lblMovieName.TabIndex = 3;
            this.lblMovieName.Text = "??";
            // 
            // lblShowTimeStart
            // 
            this.lblShowTimeStart.AutoSize = true;
            this.lblShowTimeStart.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblShowTimeStart.ForeColor = System.Drawing.Color.Gray;
            this.lblShowTimeStart.Location = new System.Drawing.Point(189, 87);
            this.lblShowTimeStart.Name = "lblShowTimeStart";
            this.lblShowTimeStart.Size = new System.Drawing.Size(21, 19);
            this.lblShowTimeStart.TabIndex = 7;
            this.lblShowTimeStart.Text = "??";
            // 
            // lblDurationTime
            // 
            this.lblDurationTime.AutoSize = true;
            this.lblDurationTime.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDurationTime.ForeColor = System.Drawing.Color.Gray;
            this.lblDurationTime.Location = new System.Drawing.Point(189, 28);
            this.lblDurationTime.Name = "lblDurationTime";
            this.lblDurationTime.Size = new System.Drawing.Size(24, 21);
            this.lblDurationTime.TabIndex = 6;
            this.lblDurationTime.Text = "??";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(21, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 19);
            this.label1.TabIndex = 10;
            this.label1.Text = "Seat Number:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(21, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 21);
            this.label2.TabIndex = 9;
            this.label2.Text = "Total Tickets:";
            // 
            // lblPrice
            // 
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblPrice.Location = new System.Drawing.Point(57, 3);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPrice.Size = new System.Drawing.Size(131, 25);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "??";
            // 
            // lblSeats
            // 
            this.lblSeats.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblSeats.Location = new System.Drawing.Point(21, 84);
            this.lblSeats.Name = "lblSeats";
            this.lblSeats.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSeats.Size = new System.Drawing.Size(158, 34);
            this.lblSeats.TabIndex = 11;
            this.lblSeats.Text = "??";
            // 
            // lblNumberOfTickets
            // 
            this.lblNumberOfTickets.AutoSize = true;
            this.lblNumberOfTickets.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblNumberOfTickets.Location = new System.Drawing.Point(131, 37);
            this.lblNumberOfTickets.Name = "lblNumberOfTickets";
            this.lblNumberOfTickets.Size = new System.Drawing.Size(24, 21);
            this.lblNumberOfTickets.TabIndex = 12;
            this.lblNumberOfTickets.Text = "??";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblNumberOfTickets);
            this.panel1.Controls.Add(this.lblSeats);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblPrice);
            this.panel1.Location = new System.Drawing.Point(576, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(191, 124);
            this.panel1.TabIndex = 13;
            // 
            // lblStatusPending
            // 
            this.lblStatusPending.AutoSize = true;
            this.lblStatusPending.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblStatusPending.Location = new System.Drawing.Point(208, 49);
            this.lblStatusPending.Name = "lblStatusPending";
            this.lblStatusPending.Size = new System.Drawing.Size(28, 25);
            this.lblStatusPending.TabIndex = 14;
            this.lblStatusPending.Text = "??";
            this.lblStatusPending.Visible = false;
            // 
            // ctrlBookingInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblStatusPending);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblShowTimeStart);
            this.Controls.Add(this.lblDurationTime);
            this.Controls.Add(this.lblMovieName);
            this.Controls.Add(this.pictureBox1);
            this.Name = "ctrlBookingInfo";
            this.Size = new System.Drawing.Size(768, 124);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblMovieName;
        private System.Windows.Forms.Label lblShowTimeStart;
        private System.Windows.Forms.Label lblDurationTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblSeats;
        private System.Windows.Forms.Label lblNumberOfTickets;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblStatusPending;
    }
}
