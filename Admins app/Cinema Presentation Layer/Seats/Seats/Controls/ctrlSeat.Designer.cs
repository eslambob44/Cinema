namespace Cinema_Presentation_Layer.Seats.Seats.Controls
{
    partial class ctrlSeat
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
            this.lblSeatName = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblSeatName
            // 
            this.lblSeatName.AutoSize = true;
            this.lblSeatName.Location = new System.Drawing.Point(1, 13);
            this.lblSeatName.Name = "lblSeatName";
            this.lblSeatName.Size = new System.Drawing.Size(52, 21);
            this.lblSeatName.TabIndex = 0;
            this.lblSeatName.Text = "label1";
            // 
            // ctrlSeat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lblSeatName);
            this.Name = "ctrlSeat";
            this.Size = new System.Drawing.Size(43, 41);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSeatName;
    }
}
