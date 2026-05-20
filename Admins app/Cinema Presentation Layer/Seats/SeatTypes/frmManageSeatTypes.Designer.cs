namespace Cinema_Presentation_Layer.Seats.SeatTypes
{
    partial class frmManageSeatTypes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageSeatTypes));
            this.dgvSeatTypes = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAddSeatType = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addNewSeatTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.UpdateSeatTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeatTypes)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSeatTypes
            // 
            this.dgvSeatTypes.AllowUserToAddRows = false;
            this.dgvSeatTypes.AllowUserToDeleteRows = false;
            this.dgvSeatTypes.AllowUserToResizeColumns = false;
            this.dgvSeatTypes.AllowUserToResizeRows = false;
            this.dgvSeatTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvSeatTypes.BackgroundColor = System.Drawing.Color.White;
            this.dgvSeatTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSeatTypes.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvSeatTypes.Location = new System.Drawing.Point(12, 107);
            this.dgvSeatTypes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvSeatTypes.MultiSelect = false;
            this.dgvSeatTypes.Name = "dgvSeatTypes";
            this.dgvSeatTypes.ReadOnly = true;
            this.dgvSeatTypes.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvSeatTypes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSeatTypes.Size = new System.Drawing.Size(331, 340);
            this.dgvSeatTypes.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(7)))), ((int)(((byte)(13)))));
            this.label1.Location = new System.Drawing.Point(15, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(325, 39);
            this.label1.TabIndex = 23;
            this.label1.Text = "Manage Seat Types";
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnClose.Location = new System.Drawing.Point(216, 452);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(127, 43);
            this.btnClose.TabIndex = 31;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAddSeatType
            // 
            this.btnAddSeatType.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAddSeatType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSeatType.Image = ((System.Drawing.Image)(resources.GetObject("btnAddSeatType.Image")));
            this.btnAddSeatType.Location = new System.Drawing.Point(289, 51);
            this.btnAddSeatType.Name = "btnAddSeatType";
            this.btnAddSeatType.Size = new System.Drawing.Size(51, 51);
            this.btnAddSeatType.TabIndex = 32;
            this.btnAddSeatType.UseVisualStyleBackColor = true;
            this.btnAddSeatType.Click += new System.EventHandler(this.addNewSeatTypeToolStripMenuItem_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewSeatTypeToolStripMenuItem,
            this.UpdateSeatTypeToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(188, 80);
            // 
            // addNewSeatTypeToolStripMenuItem
            // 
            this.addNewSeatTypeToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("addNewSeatTypeToolStripMenuItem.Image")));
            this.addNewSeatTypeToolStripMenuItem.Name = "addNewSeatTypeToolStripMenuItem";
            this.addNewSeatTypeToolStripMenuItem.Size = new System.Drawing.Size(196, 38);
            this.addNewSeatTypeToolStripMenuItem.Text = "Add new seat type";
            this.addNewSeatTypeToolStripMenuItem.Click += new System.EventHandler(this.addNewSeatTypeToolStripMenuItem_Click);
            // 
            // UpdateSeatTypeToolStripMenuItem
            // 
            this.UpdateSeatTypeToolStripMenuItem.Name = "UpdateSeatTypeToolStripMenuItem";
            this.UpdateSeatTypeToolStripMenuItem.Size = new System.Drawing.Size(196, 38);
            this.UpdateSeatTypeToolStripMenuItem.Tag = "0";
            this.UpdateSeatTypeToolStripMenuItem.Text = "Update seat type";
            this.UpdateSeatTypeToolStripMenuItem.Click += new System.EventHandler(this.UpdateSeatTypeToolStripMenuItem_Click);
            // 
            // frmManageSeatTypes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(355, 502);
            this.Controls.Add(this.btnAddSeatType);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvSeatTypes);
            this.Name = "frmManageSeatTypes";
            this.Text = "frmManageSeatTypes";
            this.Load += new System.EventHandler(this.frmManageSeatTypes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeatTypes)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSeatTypes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAddSeatType;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem addNewSeatTypeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem UpdateSeatTypeToolStripMenuItem;
    }
}