namespace Cinema_Presentation_Layer.Discounts
{
    partial class frmAddNewDiscount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddNewDiscount));
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblDiscountID = new System.Windows.Forms.Label();
            this.dtpDiscountFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpDiscountTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.nupDiscountPercentage = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDescription = new Guna.UI2.WinForms.Guna2TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbDiscountTypes = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnSelectMovie = new System.Windows.Forms.Button();
            this.lblMovie = new System.Windows.Forms.Label();
            this.lblMovieName = new System.Windows.Forms.Label();
            this.cbGenra = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblTimeFrom = new System.Windows.Forms.Label();
            this.dtpTimeFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dtpTimeTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblTimeTo = new System.Windows.Forms.Label();
            this.lblGenra = new System.Windows.Forms.Label();
            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.nupDiscountPercentage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(7)))), ((int)(((byte)(13)))));
            this.label1.Location = new System.Drawing.Point(257, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(301, 39);
            this.label1.TabIndex = 22;
            this.label1.Text = "Add New Discount";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Gray;
            this.label6.Location = new System.Drawing.Point(11, 71);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 21);
            this.label6.TabIndex = 41;
            this.label6.Text = "DiscountID:";
            // 
            // lblDiscountID
            // 
            this.lblDiscountID.AutoSize = true;
            this.lblDiscountID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountID.ForeColor = System.Drawing.Color.Gray;
            this.lblDiscountID.Location = new System.Drawing.Point(193, 71);
            this.lblDiscountID.Name = "lblDiscountID";
            this.lblDiscountID.Size = new System.Drawing.Size(24, 21);
            this.lblDiscountID.TabIndex = 40;
            this.lblDiscountID.Text = "??";
            // 
            // dtpDiscountFrom
            // 
            this.dtpDiscountFrom.Checked = true;
            this.dtpDiscountFrom.CustomFormat = "MM/dd/yyyy hh:mm tt";
            this.dtpDiscountFrom.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDiscountFrom.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpDiscountFrom.Location = new System.Drawing.Point(193, 112);
            this.dtpDiscountFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDiscountFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDiscountFrom.Name = "dtpDiscountFrom";
            this.dtpDiscountFrom.Size = new System.Drawing.Size(270, 36);
            this.dtpDiscountFrom.TabIndex = 42;
            this.dtpDiscountFrom.Value = new System.DateTime(2025, 10, 13, 17, 39, 25, 946);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(11, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 21);
            this.label2.TabIndex = 43;
            this.label2.Text = "From: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Gray;
            this.label3.Location = new System.Drawing.Point(11, 169);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 21);
            this.label3.TabIndex = 44;
            this.label3.Text = "To:";
            // 
            // dtpDiscountTo
            // 
            this.dtpDiscountTo.Checked = true;
            this.dtpDiscountTo.CustomFormat = "MM/dd/yyyy hh:mm tt";
            this.dtpDiscountTo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDiscountTo.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpDiscountTo.Location = new System.Drawing.Point(193, 161);
            this.dtpDiscountTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDiscountTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDiscountTo.Name = "dtpDiscountTo";
            this.dtpDiscountTo.Size = new System.Drawing.Size(270, 36);
            this.dtpDiscountTo.TabIndex = 45;
            this.dtpDiscountTo.Value = new System.DateTime(2025, 10, 13, 17, 39, 25, 946);
            this.dtpDiscountTo.Validating += new System.ComponentModel.CancelEventHandler(this.dtpDiscountTo_Validating);
            // 
            // nupDiscountPercentage
            // 
            this.nupDiscountPercentage.BackColor = System.Drawing.Color.Transparent;
            this.nupDiscountPercentage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.nupDiscountPercentage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nupDiscountPercentage.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nupDiscountPercentage.Location = new System.Drawing.Point(193, 214);
            this.nupDiscountPercentage.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nupDiscountPercentage.Name = "nupDiscountPercentage";
            this.nupDiscountPercentage.Size = new System.Drawing.Size(85, 29);
            this.nupDiscountPercentage.TabIndex = 46;
            this.nupDiscountPercentage.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Gray;
            this.label4.Location = new System.Drawing.Point(11, 218);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(176, 21);
            this.label4.TabIndex = 47;
            this.label4.Text = "Discount Percentage: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Gray;
            this.label5.Location = new System.Drawing.Point(11, 316);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 21);
            this.label5.TabIndex = 48;
            this.label5.Text = "Description:";
            // 
            // txtDescription
            // 
            this.txtDescription.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDescription.DefaultText = "";
            this.txtDescription.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDescription.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDescription.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDescription.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDescription.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtDescription.ForeColor = System.Drawing.Color.Black;
            this.txtDescription.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDescription.Location = new System.Drawing.Point(193, 316);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.PasswordChar = '\0';
            this.txtDescription.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtDescription.PlaceholderText = "Optional";
            this.txtDescription.SelectedText = "";
            this.txtDescription.Size = new System.Drawing.Size(472, 75);
            this.txtDescription.TabIndex = 49;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Gray;
            this.label7.Location = new System.Drawing.Point(11, 267);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(126, 21);
            this.label7.TabIndex = 50;
            this.label7.Text = "Discount  Type:";
            // 
            // cbDiscountTypes
            // 
            this.cbDiscountTypes.AutoRoundedCorners = true;
            this.cbDiscountTypes.BackColor = System.Drawing.Color.Transparent;
            this.cbDiscountTypes.BorderRadius = 14;
            this.cbDiscountTypes.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbDiscountTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDiscountTypes.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbDiscountTypes.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbDiscountTypes.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cbDiscountTypes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbDiscountTypes.ItemHeight = 25;
            this.cbDiscountTypes.Location = new System.Drawing.Point(193, 262);
            this.cbDiscountTypes.Name = "cbDiscountTypes";
            this.cbDiscountTypes.Size = new System.Drawing.Size(272, 31);
            this.cbDiscountTypes.TabIndex = 51;
            this.cbDiscountTypes.SelectedIndexChanged += new System.EventHandler(this.cbDiscountTypes_SelectedIndexChanged);
            // 
            // btnSelectMovie
            // 
            this.btnSelectMovie.BackColor = System.Drawing.Color.Silver;
            this.btnSelectMovie.ForeColor = System.Drawing.Color.Black;
            this.btnSelectMovie.Location = new System.Drawing.Point(471, 261);
            this.btnSelectMovie.Name = "btnSelectMovie";
            this.btnSelectMovie.Size = new System.Drawing.Size(133, 33);
            this.btnSelectMovie.TabIndex = 52;
            this.btnSelectMovie.Text = "Select Movie";
            this.btnSelectMovie.UseVisualStyleBackColor = false;
            this.btnSelectMovie.Visible = false;
            this.btnSelectMovie.Click += new System.EventHandler(this.btnSelectMovie_Click);
            this.btnSelectMovie.Validating += new System.ComponentModel.CancelEventHandler(this.btnSelectMovie_Validating);
            // 
            // lblMovie
            // 
            this.lblMovie.AutoSize = true;
            this.lblMovie.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMovie.ForeColor = System.Drawing.Color.Gray;
            this.lblMovie.Location = new System.Drawing.Point(11, 422);
            this.lblMovie.Name = "lblMovie";
            this.lblMovie.Size = new System.Drawing.Size(62, 21);
            this.lblMovie.TabIndex = 54;
            this.lblMovie.Text = "Movie:";
            this.lblMovie.Visible = false;
            // 
            // lblMovieName
            // 
            this.lblMovieName.AutoSize = true;
            this.lblMovieName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMovieName.ForeColor = System.Drawing.Color.Gray;
            this.lblMovieName.Location = new System.Drawing.Point(111, 422);
            this.lblMovieName.Name = "lblMovieName";
            this.lblMovieName.Size = new System.Drawing.Size(24, 21);
            this.lblMovieName.TabIndex = 53;
            this.lblMovieName.Text = "??";
            this.lblMovieName.Visible = false;
            // 
            // cbGenra
            // 
            this.cbGenra.AutoRoundedCorners = true;
            this.cbGenra.BackColor = System.Drawing.Color.Transparent;
            this.cbGenra.BorderRadius = 14;
            this.cbGenra.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbGenra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbGenra.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbGenra.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbGenra.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cbGenra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbGenra.ItemHeight = 25;
            this.cbGenra.Location = new System.Drawing.Point(193, 417);
            this.cbGenra.Name = "cbGenra";
            this.cbGenra.Size = new System.Drawing.Size(272, 31);
            this.cbGenra.TabIndex = 56;
            this.cbGenra.Visible = false;
            // 
            // lblTimeFrom
            // 
            this.lblTimeFrom.AutoSize = true;
            this.lblTimeFrom.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeFrom.ForeColor = System.Drawing.Color.Gray;
            this.lblTimeFrom.Location = new System.Drawing.Point(14, 422);
            this.lblTimeFrom.Name = "lblTimeFrom";
            this.lblTimeFrom.Size = new System.Drawing.Size(99, 21);
            this.lblTimeFrom.TabIndex = 55;
            this.lblTimeFrom.Text = "Time From: ";
            this.lblTimeFrom.Visible = false;
            // 
            // dtpTimeFrom
            // 
            this.dtpTimeFrom.Checked = true;
            this.dtpTimeFrom.CustomFormat = "hh:mm tt";
            this.dtpTimeFrom.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Location = new System.Drawing.Point(193, 414);
            this.dtpTimeFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpTimeFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Size = new System.Drawing.Size(127, 36);
            this.dtpTimeFrom.TabIndex = 57;
            this.dtpTimeFrom.Value = new System.DateTime(2025, 10, 13, 12, 0, 0, 0);
            this.dtpTimeFrom.Visible = false;
            // 
            // dtpTimeTo
            // 
            this.dtpTimeTo.Checked = true;
            this.dtpTimeTo.CustomFormat = "hh:mm tt";
            this.dtpTimeTo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Location = new System.Drawing.Point(193, 466);
            this.dtpTimeTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpTimeTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Size = new System.Drawing.Size(127, 36);
            this.dtpTimeTo.TabIndex = 58;
            this.dtpTimeTo.Value = new System.DateTime(2025, 10, 13, 12, 15, 0, 0);
            this.dtpTimeTo.Visible = false;
            this.dtpTimeTo.Validating += new System.ComponentModel.CancelEventHandler(this.dtpTimeTo_Validating);
            // 
            // lblTimeTo
            // 
            this.lblTimeTo.AutoSize = true;
            this.lblTimeTo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeTo.ForeColor = System.Drawing.Color.Gray;
            this.lblTimeTo.Location = new System.Drawing.Point(14, 474);
            this.lblTimeTo.Name = "lblTimeTo";
            this.lblTimeTo.Size = new System.Drawing.Size(74, 21);
            this.lblTimeTo.TabIndex = 59;
            this.lblTimeTo.Text = "Time To:";
            this.lblTimeTo.Visible = false;
            // 
            // lblGenra
            // 
            this.lblGenra.AutoSize = true;
            this.lblGenra.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenra.ForeColor = System.Drawing.Color.Gray;
            this.lblGenra.Location = new System.Drawing.Point(11, 422);
            this.lblGenra.Name = "lblGenra";
            this.lblGenra.Size = new System.Drawing.Size(59, 21);
            this.lblGenra.TabIndex = 60;
            this.lblGenra.Text = "Genra:";
            this.lblGenra.Visible = false;
            // 
            // btnAdd
            // 
            this.btnAdd.AutoRoundedCorners = true;
            this.btnAdd.BorderRadius = 21;
            this.btnAdd.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdd.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdd.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdd.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(134)))), ((int)(((byte)(193)))));
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(188, 545);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(437, 45);
            this.btnAdd.TabIndex = 61;
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnClose.Location = new System.Drawing.Point(662, 582);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(127, 43);
            this.btnClose.TabIndex = 62;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.lblGenra);
            this.panel1.Controls.Add(this.lblTimeTo);
            this.panel1.Controls.Add(this.dtpTimeTo);
            this.panel1.Controls.Add(this.dtpTimeFrom);
            this.panel1.Controls.Add(this.cbGenra);
            this.panel1.Controls.Add(this.lblTimeFrom);
            this.panel1.Controls.Add(this.lblMovie);
            this.panel1.Controls.Add(this.lblMovieName);
            this.panel1.Controls.Add(this.btnSelectMovie);
            this.panel1.Controls.Add(this.cbDiscountTypes);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txtDescription);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nupDiscountPercentage);
            this.panel1.Controls.Add(this.dtpDiscountTo);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dtpDiscountFrom);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.lblDiscountID);
            this.panel1.Location = new System.Drawing.Point(1, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(684, 624);
            this.panel1.TabIndex = 63;
            // 
            // frmAddNewDiscount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 637);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Name = "frmAddNewDiscount";
            this.Text = "frmAddNewDiscount";
            this.Load += new System.EventHandler(this.frmAddNewDiscount_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nupDiscountPercentage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblDiscountID;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDiscountFrom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDiscountTo;
        private Guna.UI2.WinForms.Guna2NumericUpDown nupDiscountPercentage;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2TextBox txtDescription;
        private System.Windows.Forms.Label label7;
        private Guna.UI2.WinForms.Guna2ComboBox cbDiscountTypes;
        private System.Windows.Forms.Button btnSelectMovie;
        private System.Windows.Forms.Label lblMovie;
        private System.Windows.Forms.Label lblMovieName;
        private Guna.UI2.WinForms.Guna2ComboBox cbGenra;
        private System.Windows.Forms.Label lblTimeFrom;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpTimeFrom;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpTimeTo;
        private System.Windows.Forms.Label lblTimeTo;
        private System.Windows.Forms.Label lblGenra;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panel1;
    }
}