namespace Cinema_Client_Presentation.Movies.Controllers
{
    partial class ctrlShortMovieInfo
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
            this.pbMovieImage = new System.Windows.Forms.PictureBox();
            this.lblMovieName = new System.Windows.Forms.Label();
            this.lblBreef = new System.Windows.Forms.Label();
            this.lblRating = new System.Windows.Forms.Label();
            this.btnBuyTickets = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbMovieImage)).BeginInit();
            this.SuspendLayout();
            // 
            // pbMovieImage
            // 
            this.pbMovieImage.Location = new System.Drawing.Point(11, 3);
            this.pbMovieImage.Name = "pbMovieImage";
            this.pbMovieImage.Size = new System.Drawing.Size(240, 208);
            this.pbMovieImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbMovieImage.TabIndex = 0;
            this.pbMovieImage.TabStop = false;
            // 
            // lblMovieName
            // 
            this.lblMovieName.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblMovieName.Location = new System.Drawing.Point(6, 214);
            this.lblMovieName.Name = "lblMovieName";
            this.lblMovieName.Size = new System.Drawing.Size(240, 24);
            this.lblMovieName.TabIndex = 1;
            this.lblMovieName.Text = "??";
            // 
            // lblBreef
            // 
            this.lblBreef.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblBreef.ForeColor = System.Drawing.Color.Gray;
            this.lblBreef.Location = new System.Drawing.Point(11, 251);
            this.lblBreef.Name = "lblBreef";
            this.lblBreef.Size = new System.Drawing.Size(240, 70);
            this.lblBreef.TabIndex = 2;
            this.lblBreef.Text = "??";
            // 
            // lblRating
            // 
            this.lblRating.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRating.ForeColor = System.Drawing.Color.Gray;
            this.lblRating.Location = new System.Drawing.Point(209, 330);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(42, 20);
            this.lblRating.TabIndex = 3;
            this.lblRating.Text = "??";
            // 
            // btnBuyTickets
            // 
            this.btnBuyTickets.AutoRoundedCorners = true;
            this.btnBuyTickets.BorderRadius = 15;
            this.btnBuyTickets.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBuyTickets.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBuyTickets.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBuyTickets.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBuyTickets.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.btnBuyTickets.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBuyTickets.ForeColor = System.Drawing.Color.White;
            this.btnBuyTickets.Location = new System.Drawing.Point(7, 324);
            this.btnBuyTickets.Name = "btnBuyTickets";
            this.btnBuyTickets.Size = new System.Drawing.Size(91, 32);
            this.btnBuyTickets.TabIndex = 4;
            this.btnBuyTickets.Text = "Buy tickets";
            this.btnBuyTickets.Click += new System.EventHandler(this.btnBuyTickets_Click);
            // 
            // ctrlShortMovieInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnBuyTickets);
            this.Controls.Add(this.lblRating);
            this.Controls.Add(this.lblBreef);
            this.Controls.Add(this.lblMovieName);
            this.Controls.Add(this.pbMovieImage);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ctrlShortMovieInfo";
            this.Size = new System.Drawing.Size(264, 372);
            ((System.ComponentModel.ISupportInitialize)(this.pbMovieImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbMovieImage;
        private System.Windows.Forms.Label lblMovieName;
        private System.Windows.Forms.Label lblBreef;
        private System.Windows.Forms.Label lblRating;
        private Guna.UI2.WinForms.Guna2Button btnBuyTickets;
    }
}
