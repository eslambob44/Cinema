namespace Cinema_Client_Presentation.Movies
{
    partial class frmMoiveInfo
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
            this.ctrlMovieInfo1 = new Cinema_Client_Presentation.Movies.Controls.ctrlMovieInfo();
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBook = new Guna.UI2.WinForms.Guna2Button();
            this.lblDateTitle = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctrlMovieInfo1
            // 
            this.ctrlMovieInfo1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlMovieInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlMovieInfo1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ctrlMovieInfo1.IsFavorite = false;
            this.ctrlMovieInfo1.Location = new System.Drawing.Point(113, 12);
            this.ctrlMovieInfo1.Name = "ctrlMovieInfo1";
            this.ctrlMovieInfo1.Size = new System.Drawing.Size(916, 416);
            this.ctrlMovieInfo1.TabIndex = 0;
            this.ctrlMovieInfo1.OnFavoriteMovieButtonClick += new System.EventHandler(this.ctrlMovieInfo1_OnFavoriteMovieButtonClick);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.flowLayoutPanel1);
            this.panel1.Controls.Add(this.btnBook);
            this.panel1.Location = new System.Drawing.Point(113, 466);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(916, 100);
            this.panel1.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 14);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(743, 67);
            this.flowLayoutPanel1.TabIndex = 9;
            // 
            // btnBook
            // 
            this.btnBook.AutoRoundedCorners = true;
            this.btnBook.BorderRadius = 21;
            this.btnBook.CustomBorderColor = System.Drawing.Color.White;
            this.btnBook.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBook.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBook.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBook.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBook.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.btnBook.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBook.ForeColor = System.Drawing.Color.White;
            this.btnBook.Location = new System.Drawing.Point(749, 24);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(150, 44);
            this.btnBook.TabIndex = 8;
            this.btnBook.Text = "Book now";
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // lblDateTitle
            // 
            this.lblDateTitle.AutoSize = true;
            this.lblDateTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblDateTitle.Location = new System.Drawing.Point(108, 431);
            this.lblDateTitle.Name = "lblDateTitle";
            this.lblDateTitle.Size = new System.Drawing.Size(121, 25);
            this.lblDateTitle.TabIndex = 3;
            this.lblDateTitle.Text = "Choose Date";
            // 
            // frmMoiveInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1059, 581);
            this.Controls.Add(this.lblDateTitle);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ctrlMovieInfo1);
            this.Name = "frmMoiveInfo";
            this.Text = "frmMoiveInfo";
            this.Load += new System.EventHandler(this.frmMoiveInfo_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.ctrlMovieInfo ctrlMovieInfo1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Guna.UI2.WinForms.Guna2Button btnBook;
        private System.Windows.Forms.Label lblDateTitle;
    }
}