namespace Cinema_Client_Presentation.Movies
{
    partial class frmBookMovie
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.ctrlShowTimeSeats1 = new Cinema_Client_Presentation.Seats.Controls.ctrlShowTimeSeats();
            this.btnContinue = new Guna.UI2.WinForms.Guna2Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.flowLayoutPanel1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(239, 243);
            this.panel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 74);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(169, 166);
            this.flowLayoutPanel1.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(13, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 30);
            this.label1.TabIndex = 6;
            this.label1.Text = "Available Timings";
            // 
            // ctrlShowTimeSeats1
            // 
            this.ctrlShowTimeSeats1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlShowTimeSeats1.BackColor = System.Drawing.Color.White;
            this.ctrlShowTimeSeats1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ctrlShowTimeSeats1.Location = new System.Drawing.Point(267, 12);
            this.ctrlShowTimeSeats1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ctrlShowTimeSeats1.Name = "ctrlShowTimeSeats1";
            this.ctrlShowTimeSeats1.Size = new System.Drawing.Size(744, 353);
            this.ctrlShowTimeSeats1.TabIndex = 1;
            this.ctrlShowTimeSeats1.onClick += new System.EventHandler(this.ctrlShowTimeSeats1_onClick);
            // 
            // btnContinue
            // 
            this.btnContinue.AutoRoundedCorners = true;
            this.btnContinue.BorderRadius = 21;
            this.btnContinue.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnContinue.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnContinue.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnContinue.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnContinue.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.btnContinue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnContinue.ForeColor = System.Drawing.Color.White;
            this.btnContinue.Location = new System.Drawing.Point(422, 387);
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Size = new System.Drawing.Size(180, 45);
            this.btnContinue.TabIndex = 3;
            this.btnContinue.Text = "Continue->";
            this.btnContinue.Click += new System.EventHandler(this.btnContinue_Click);
            // 
            // frmBookMovie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 445);
            this.Controls.Add(this.btnContinue);
            this.Controls.Add(this.ctrlShowTimeSeats1);
            this.Controls.Add(this.panel1);
            this.Name = "frmBookMovie";
            this.Text = "frmBookMovie";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBookMovie_FormClosing);
            this.Load += new System.EventHandler(this.frmBookMovie_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private Seats.Controls.ctrlShowTimeSeats ctrlShowTimeSeats1;
        private Guna.UI2.WinForms.Guna2Button btnContinue;
    }
}