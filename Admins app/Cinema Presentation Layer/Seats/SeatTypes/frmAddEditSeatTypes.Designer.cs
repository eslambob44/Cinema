namespace Cinema_Presentation_Layer.Seats.SeatTypes
{
    partial class frmAddEditSeatTypes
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddEditSeatTypes));
            this.txtAdditionalCost = new Guna.UI2.WinForms.Guna2TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblSeatTypeID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSeatType = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblRecords = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnEnter = new Guna.UI2.WinForms.Guna2Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtAdditionalCost
            // 
            this.txtAdditionalCost.AutoRoundedCorners = true;
            this.txtAdditionalCost.BorderRadius = 15;
            this.txtAdditionalCost.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAdditionalCost.DefaultText = "";
            this.txtAdditionalCost.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAdditionalCost.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAdditionalCost.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAdditionalCost.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAdditionalCost.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAdditionalCost.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtAdditionalCost.ForeColor = System.Drawing.Color.Black;
            this.txtAdditionalCost.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAdditionalCost.Location = new System.Drawing.Point(154, 118);
            this.txtAdditionalCost.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.txtAdditionalCost.Name = "txtAdditionalCost";
            this.txtAdditionalCost.PasswordChar = '\0';
            this.txtAdditionalCost.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtAdditionalCost.PlaceholderText = "Enter additional cost";
            this.txtAdditionalCost.SelectedText = "";
            this.txtAdditionalCost.Size = new System.Drawing.Size(221, 32);
            this.txtAdditionalCost.TabIndex = 1;
            this.txtAdditionalCost.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAdditionalCost_KeyPress);
            this.txtAdditionalCost.Validating += new System.ComponentModel.CancelEventHandler(this.txtAdditionalCost_Validating);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(9, 26);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(108, 21);
            this.label6.TabIndex = 36;
            this.label6.Text = "Seat Type ID:";
            // 
            // lblSeatTypeID
            // 
            this.lblSeatTypeID.AutoSize = true;
            this.lblSeatTypeID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeatTypeID.Location = new System.Drawing.Point(123, 26);
            this.lblSeatTypeID.Name = "lblSeatTypeID";
            this.lblSeatTypeID.Size = new System.Drawing.Size(24, 21);
            this.lblSeatTypeID.TabIndex = 35;
            this.lblSeatTypeID.Text = "??";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(9, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 21);
            this.label4.TabIndex = 34;
            this.label4.Text = "Additional Cost:";
            // 
            // txtSeatType
            // 
            this.txtSeatType.AutoRoundedCorners = true;
            this.txtSeatType.BorderRadius = 15;
            this.txtSeatType.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSeatType.DefaultText = "";
            this.txtSeatType.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSeatType.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSeatType.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSeatType.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSeatType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSeatType.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtSeatType.ForeColor = System.Drawing.Color.Black;
            this.txtSeatType.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSeatType.Location = new System.Drawing.Point(154, 69);
            this.txtSeatType.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.txtSeatType.Name = "txtSeatType";
            this.txtSeatType.PasswordChar = '\0';
            this.txtSeatType.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtSeatType.PlaceholderText = "Enter Seat Type";
            this.txtSeatType.SelectedText = "";
            this.txtSeatType.Size = new System.Drawing.Size(221, 32);
            this.txtSeatType.TabIndex = 0;
            this.txtSeatType.Validating += new System.ComponentModel.CancelEventHandler(this.txtSeatType_Validating);
            // 
            // lblRecords
            // 
            this.lblRecords.AutoSize = true;
            this.lblRecords.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecords.Location = new System.Drawing.Point(9, 75);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Size = new System.Drawing.Size(137, 21);
            this.lblRecords.TabIndex = 32;
            this.lblRecords.Text = "Seat Type Name:";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtAdditionalCost);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.lblSeatTypeID);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtSeatType);
            this.panel1.Controls.Add(this.lblRecords);
            this.panel1.Location = new System.Drawing.Point(12, 84);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(483, 169);
            this.panel1.TabIndex = 38;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(7)))), ((int)(((byte)(13)))));
            this.lblFormTitle.Location = new System.Drawing.Point(92, 25);
            this.lblFormTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(322, 39);
            this.lblFormTitle.TabIndex = 39;
            this.lblFormTitle.Text = "Add New Seat Type";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnEnter
            // 
            this.btnEnter.AutoRoundedCorners = true;
            this.btnEnter.BorderRadius = 21;
            this.btnEnter.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEnter.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEnter.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEnter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEnter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(134)))), ((int)(((byte)(193)))));
            this.btnEnter.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.btnEnter.ForeColor = System.Drawing.Color.White;
            this.btnEnter.Location = new System.Drawing.Point(56, 259);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(394, 45);
            this.btnEnter.TabIndex = 2;
            this.btnEnter.Text = "Enter";
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnClose.Location = new System.Drawing.Point(368, 319);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(127, 43);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // frmAddEditSeatTypes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(507, 378);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnEnter);
            this.Controls.Add(this.lblFormTitle);
            this.Controls.Add(this.panel1);
            this.Name = "frmAddEditSeatTypes";
            this.Text = "frmAddEditSeatTypes";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtAdditionalCost;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblSeatTypeID;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2TextBox txtSeatType;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Guna.UI2.WinForms.Guna2Button btnEnter;
        private System.Windows.Forms.Button btnClose;
    }
}