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
            this.guna2CheckBox1 = new Guna.UI2.WinForms.Guna2CheckBox();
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
            // guna2CheckBox1
            // 
            this.guna2CheckBox1.AutoSize = true;
            this.guna2CheckBox1.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2CheckBox1.CheckedState.BorderRadius = 0;
            this.guna2CheckBox1.CheckedState.BorderThickness = 0;
            this.guna2CheckBox1.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2CheckBox1.Location = new System.Drawing.Point(231, 234);
            this.guna2CheckBox1.Name = "guna2CheckBox1";
            this.guna2CheckBox1.Size = new System.Drawing.Size(15, 14);
            this.guna2CheckBox1.TabIndex = 7;
            this.guna2CheckBox1.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.guna2CheckBox1.UncheckedState.BorderRadius = 0;
            this.guna2CheckBox1.UncheckedState.BorderThickness = 0;
            this.guna2CheckBox1.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.guna2CheckBox1.Visible = false;
            this.guna2CheckBox1.CheckedChanged += new System.EventHandler(this.guna2CheckBox1_CheckedChanged);
            // 
            // ctrlShortMovieInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2CheckBox1);
            this.Controls.Add(this.lblRating);
            this.Controls.Add(this.lblBreef);
            this.Controls.Add(this.lblMovieName);
            this.Controls.Add(this.pbMovieImage);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ctrlShortMovieInfo";
            this.Size = new System.Drawing.Size(264, 372);
            ((System.ComponentModel.ISupportInitialize)(this.pbMovieImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbMovieImage;
        private System.Windows.Forms.Label lblMovieName;
        private System.Windows.Forms.Label lblBreef;
        private System.Windows.Forms.Label lblRating;
        private Guna.UI2.WinForms.Guna2CheckBox guna2CheckBox1;
    }
}
