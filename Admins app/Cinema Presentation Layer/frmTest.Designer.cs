namespace Cinema_Presentation_Layer
{
    partial class frmTest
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
            this.ctrlMovieBasedDiscountInfo1 = new Cinema_Presentation_Layer.Movies.Controls.Discounts.ctrlMovieBasedDiscountInfo();
            this.ctrlGenraBasedDiscountInfo1 = new Cinema_Presentation_Layer.Movies.Controls.Discounts.ctrlGenraBasedDiscountInfo();
            this.ctrlShowTimeBasedDiscountInfo1 = new Cinema_Presentation_Layer.Movies.Controls.Discounts.ctrlShowTimeBasedDiscountInfo();
            this.ctrlBaseDiscountInfo1 = new Cinema_Presentation_Layer.Movies.Controls.ctrlBaseDiscountInfo();
            this.SuspendLayout();
            // 
            // ctrlMovieBasedDiscountInfo1
            // 
            this.ctrlMovieBasedDiscountInfo1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlMovieBasedDiscountInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlMovieBasedDiscountInfo1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ctrlMovieBasedDiscountInfo1.Location = new System.Drawing.Point(12, 12);
            this.ctrlMovieBasedDiscountInfo1.Name = "ctrlMovieBasedDiscountInfo1";
            this.ctrlMovieBasedDiscountInfo1.Size = new System.Drawing.Size(603, 436);
            this.ctrlMovieBasedDiscountInfo1.TabIndex = 0;
            // 
            // ctrlGenraBasedDiscountInfo1
            // 
            this.ctrlGenraBasedDiscountInfo1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlGenraBasedDiscountInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlGenraBasedDiscountInfo1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ctrlGenraBasedDiscountInfo1.Location = new System.Drawing.Point(12, 454);
            this.ctrlGenraBasedDiscountInfo1.Name = "ctrlGenraBasedDiscountInfo1";
            this.ctrlGenraBasedDiscountInfo1.Size = new System.Drawing.Size(603, 422);
            this.ctrlGenraBasedDiscountInfo1.TabIndex = 1;
            // 
            // ctrlShowTimeBasedDiscountInfo1
            // 
            this.ctrlShowTimeBasedDiscountInfo1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlShowTimeBasedDiscountInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlShowTimeBasedDiscountInfo1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ctrlShowTimeBasedDiscountInfo1.Location = new System.Drawing.Point(622, 14);
            this.ctrlShowTimeBasedDiscountInfo1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ctrlShowTimeBasedDiscountInfo1.Name = "ctrlShowTimeBasedDiscountInfo1";
            this.ctrlShowTimeBasedDiscountInfo1.Size = new System.Drawing.Size(603, 464);
            this.ctrlShowTimeBasedDiscountInfo1.TabIndex = 2;
            // 
            // ctrlBaseDiscountInfo1
            // 
            this.ctrlBaseDiscountInfo1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlBaseDiscountInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlBaseDiscountInfo1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlBaseDiscountInfo1.Location = new System.Drawing.Point(622, 476);
            this.ctrlBaseDiscountInfo1.Name = "ctrlBaseDiscountInfo1";
            this.ctrlBaseDiscountInfo1.Size = new System.Drawing.Size(596, 302);
            this.ctrlBaseDiscountInfo1.TabIndex = 3;
            // 
            // frmTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1369, 964);
            this.Controls.Add(this.ctrlBaseDiscountInfo1);
            this.Controls.Add(this.ctrlShowTimeBasedDiscountInfo1);
            this.Controls.Add(this.ctrlGenraBasedDiscountInfo1);
            this.Controls.Add(this.ctrlMovieBasedDiscountInfo1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmTest";
            this.Text = "frmTest";
            this.Load += new System.EventHandler(this.frmTest_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Movies.Controls.Discounts.ctrlMovieBasedDiscountInfo ctrlMovieBasedDiscountInfo1;
        private Movies.Controls.Discounts.ctrlGenraBasedDiscountInfo ctrlGenraBasedDiscountInfo1;
        private Movies.Controls.Discounts.ctrlShowTimeBasedDiscountInfo ctrlShowTimeBasedDiscountInfo1;
        private Movies.Controls.ctrlBaseDiscountInfo ctrlBaseDiscountInfo1;
    }
}