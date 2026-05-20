namespace Cinema_Client_Presentation.Movies.Controls
{
    partial class ctrlMovieInfo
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
            this.lblRating = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblBreef = new System.Windows.Forms.Label();
            this.btnAddToFavorite = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(277, 416);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblMovieName
            // 
            this.lblMovieName.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblMovieName.Location = new System.Drawing.Point(283, 35);
            this.lblMovieName.Name = "lblMovieName";
            this.lblMovieName.Size = new System.Drawing.Size(684, 24);
            this.lblMovieName.TabIndex = 2;
            this.lblMovieName.Text = "??";
            // 
            // lblRating
            // 
            this.lblRating.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRating.ForeColor = System.Drawing.Color.Gray;
            this.lblRating.Location = new System.Drawing.Point(284, 78);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(646, 20);
            this.lblRating.TabIndex = 4;
            this.lblRating.Text = "??";
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.Color.Gray;
            this.lblDescription.Location = new System.Drawing.Point(284, 119);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(576, 70);
            this.lblDescription.TabIndex = 5;
            this.lblDescription.Text = "??";
            // 
            // lblBreef
            // 
            this.lblBreef.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblBreef.ForeColor = System.Drawing.Color.Black;
            this.lblBreef.Location = new System.Drawing.Point(283, 204);
            this.lblBreef.Name = "lblBreef";
            this.lblBreef.Size = new System.Drawing.Size(664, 40);
            this.lblBreef.TabIndex = 6;
            this.lblBreef.Text = "??";
            // 
            // btnAddToFavorite
            // 
            this.btnAddToFavorite.AutoRoundedCorners = true;
            this.btnAddToFavorite.BackColor = System.Drawing.SystemColors.Window;
            this.btnAddToFavorite.BorderRadius = 19;
            this.btnAddToFavorite.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddToFavorite.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddToFavorite.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddToFavorite.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddToFavorite.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.btnAddToFavorite.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btnAddToFavorite.ForeColor = System.Drawing.Color.White;
            this.btnAddToFavorite.Image = global::Cinema_Client_Presentation.Properties.Resources.games_card_hearts;
            this.btnAddToFavorite.Location = new System.Drawing.Point(288, 256);
            this.btnAddToFavorite.Name = "btnAddToFavorite";
            this.btnAddToFavorite.Size = new System.Drawing.Size(40, 40);
            this.btnAddToFavorite.TabIndex = 8;
            this.btnAddToFavorite.Click += new System.EventHandler(this.btnAddToFavorite_Click);
            // 
            // ctrlMovieInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnAddToFavorite);
            this.Controls.Add(this.lblBreef);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblRating);
            this.Controls.Add(this.lblMovieName);
            this.Controls.Add(this.pictureBox1);
            this.Name = "ctrlMovieInfo";
            this.Size = new System.Drawing.Size(970, 416);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblMovieName;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblBreef;
        private Guna.UI2.WinForms.Guna2Button btnAddToFavorite;
    }
}
