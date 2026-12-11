namespace TahananCMS
{
    partial class ucReservations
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvReservations = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2Panel5 = new Guna.UI2.WinForms.Guna2Panel();
            this.cmbResStatusFilter = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtSearchReservation = new Guna.UI2.WinForms.Guna2TextBox();
            this.cardCancelled = new Guna.UI2.WinForms.Guna2Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.lblCancelledBookings = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cardConfirmed = new Guna.UI2.WinForms.Guna2Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.lblConfirmedBookings = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cardPending = new Guna.UI2.WinForms.Guna2Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPendingBookings = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cardTotalBookings = new Guna.UI2.WinForms.Guna2Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTotalBookings = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAddReservation = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
            this.guna2Panel5.SuspendLayout();
            this.cardCancelled.SuspendLayout();
            this.cardConfirmed.SuspendLayout();
            this.cardPending.SuspendLayout();
            this.cardTotalBookings.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.dgvReservations);
            this.guna2Panel1.Controls.Add(this.guna2Panel5);
            this.guna2Panel1.Controls.Add(this.cardCancelled);
            this.guna2Panel1.Controls.Add(this.cardConfirmed);
            this.guna2Panel1.Controls.Add(this.cardPending);
            this.guna2Panel1.Controls.Add(this.cardTotalBookings);
            this.guna2Panel1.Controls.Add(this.btnAddReservation);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1416, 895);
            this.guna2Panel1.TabIndex = 0;
            // 
            // dgvReservations
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvReservations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReservations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvReservations.ColumnHeadersHeight = 4;
            this.dgvReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReservations.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvReservations.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReservations.Location = new System.Drawing.Point(19, 391);
            this.dgvReservations.Name = "dgvReservations";
            this.dgvReservations.RowHeadersVisible = false;
            this.dgvReservations.RowHeadersWidth = 62;
            this.dgvReservations.RowTemplate.Height = 28;
            this.dgvReservations.Size = new System.Drawing.Size(1378, 481);
            this.dgvReservations.TabIndex = 14;
            this.dgvReservations.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvReservations.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReservations.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvReservations.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReservations.ThemeStyle.RowsStyle.Height = 28;
            // 
            // guna2Panel5
            // 
            this.guna2Panel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel5.Controls.Add(this.cmbResStatusFilter);
            this.guna2Panel5.Controls.Add(this.txtSearchReservation);
            this.guna2Panel5.FillColor = System.Drawing.Color.Beige;
            this.guna2Panel5.Location = new System.Drawing.Point(19, 281);
            this.guna2Panel5.Name = "guna2Panel5";
            this.guna2Panel5.Size = new System.Drawing.Size(1378, 88);
            this.guna2Panel5.TabIndex = 13;
            // 
            // cmbResStatusFilter
            // 
            this.cmbResStatusFilter.BackColor = System.Drawing.Color.Transparent;
            this.cmbResStatusFilter.BorderRadius = 10;
            this.cmbResStatusFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbResStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResStatusFilter.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbResStatusFilter.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbResStatusFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbResStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbResStatusFilter.ItemHeight = 30;
            this.cmbResStatusFilter.Location = new System.Drawing.Point(461, 28);
            this.cmbResStatusFilter.Name = "cmbResStatusFilter";
            this.cmbResStatusFilter.Size = new System.Drawing.Size(189, 36);
            this.cmbResStatusFilter.TabIndex = 1;
            // 
            // txtSearchReservation
            // 
            this.txtSearchReservation.BorderRadius = 10;
            this.txtSearchReservation.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchReservation.DefaultText = "";
            this.txtSearchReservation.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchReservation.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchReservation.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchReservation.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchReservation.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchReservation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchReservation.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchReservation.Location = new System.Drawing.Point(24, 27);
            this.txtSearchReservation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSearchReservation.Name = "txtSearchReservation";
            this.txtSearchReservation.PlaceholderText = "";
            this.txtSearchReservation.SelectedText = "";
            this.txtSearchReservation.Size = new System.Drawing.Size(414, 37);
            this.txtSearchReservation.TabIndex = 0;
            // 
            // cardCancelled
            // 
            this.cardCancelled.BackColor = System.Drawing.Color.Transparent;
            this.cardCancelled.BorderRadius = 20;
            this.cardCancelled.Controls.Add(this.label10);
            this.cardCancelled.Controls.Add(this.lblCancelledBookings);
            this.cardCancelled.Controls.Add(this.label12);
            this.cardCancelled.FillColor = System.Drawing.Color.Beige;
            this.cardCancelled.Location = new System.Drawing.Point(1065, 84);
            this.cardCancelled.Name = "cardCancelled";
            this.cardCancelled.Size = new System.Drawing.Size(332, 167);
            this.cardCancelled.TabIndex = 10;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(20, 119);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(208, 21);
            this.label10.TabIndex = 2;
            this.label10.Text = "Released back to inventory";
            // 
            // lblCancelledBookings
            // 
            this.lblCancelledBookings.AutoSize = true;
            this.lblCancelledBookings.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelledBookings.Location = new System.Drawing.Point(16, 61);
            this.lblCancelledBookings.Name = "lblCancelledBookings";
            this.lblCancelledBookings.Size = new System.Drawing.Size(45, 46);
            this.lblCancelledBookings.TabIndex = 1;
            this.lblCancelledBookings.Text = "0";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(19, 25);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(176, 25);
            this.label12.TabIndex = 0;
            this.label12.Text = "Cancelled / Expired";
            // 
            // cardConfirmed
            // 
            this.cardConfirmed.BackColor = System.Drawing.Color.Transparent;
            this.cardConfirmed.BorderRadius = 20;
            this.cardConfirmed.Controls.Add(this.label7);
            this.cardConfirmed.Controls.Add(this.lblConfirmedBookings);
            this.cardConfirmed.Controls.Add(this.label9);
            this.cardConfirmed.FillColor = System.Drawing.Color.Beige;
            this.cardConfirmed.Location = new System.Drawing.Point(715, 84);
            this.cardConfirmed.Name = "cardConfirmed";
            this.cardConfirmed.Size = new System.Drawing.Size(332, 167);
            this.cardConfirmed.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(20, 119);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(194, 21);
            this.label7.TabIndex = 2;
            this.label7.Text = "Payment verified · locked";
            // 
            // lblConfirmedBookings
            // 
            this.lblConfirmedBookings.AutoSize = true;
            this.lblConfirmedBookings.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmedBookings.Location = new System.Drawing.Point(16, 61);
            this.lblConfirmedBookings.Name = "lblConfirmedBookings";
            this.lblConfirmedBookings.Size = new System.Drawing.Size(45, 46);
            this.lblConfirmedBookings.TabIndex = 1;
            this.lblConfirmedBookings.Text = "0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(19, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(158, 25);
            this.label9.TabIndex = 0;
            this.label9.Text = "Confirmed Deeds";
            // 
            // cardPending
            // 
            this.cardPending.BackColor = System.Drawing.Color.Transparent;
            this.cardPending.BorderRadius = 20;
            this.cardPending.Controls.Add(this.label4);
            this.cardPending.Controls.Add(this.lblPendingBookings);
            this.cardPending.Controls.Add(this.label6);
            this.cardPending.FillColor = System.Drawing.Color.Beige;
            this.cardPending.Location = new System.Drawing.Point(365, 84);
            this.cardPending.Name = "cardPending";
            this.cardPending.Size = new System.Drawing.Size(332, 167);
            this.cardPending.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 119);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(193, 21);
            this.label4.TabIndex = 2;
            this.label4.Text = "Awaiting balance or docs";
            // 
            // lblPendingBookings
            // 
            this.lblPendingBookings.AutoSize = true;
            this.lblPendingBookings.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingBookings.Location = new System.Drawing.Point(16, 61);
            this.lblPendingBookings.Name = "lblPendingBookings";
            this.lblPendingBookings.Size = new System.Drawing.Size(45, 46);
            this.lblPendingBookings.TabIndex = 1;
            this.lblPendingBookings.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(19, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(198, 25);
            this.label6.TabIndex = 0;
            this.label6.Text = "Pending Confirmation";
            // 
            // cardTotalBookings
            // 
            this.cardTotalBookings.BackColor = System.Drawing.Color.Transparent;
            this.cardTotalBookings.BorderRadius = 20;
            this.cardTotalBookings.Controls.Add(this.label3);
            this.cardTotalBookings.Controls.Add(this.lblTotalBookings);
            this.cardTotalBookings.Controls.Add(this.label1);
            this.cardTotalBookings.FillColor = System.Drawing.Color.Beige;
            this.cardTotalBookings.Location = new System.Drawing.Point(19, 84);
            this.cardTotalBookings.Name = "cardTotalBookings";
            this.cardTotalBookings.Size = new System.Drawing.Size(332, 167);
            this.cardTotalBookings.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(213, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "Active, pending & completed";
            // 
            // lblTotalBookings
            // 
            this.lblTotalBookings.AutoSize = true;
            this.lblTotalBookings.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBookings.Location = new System.Drawing.Point(16, 61);
            this.lblTotalBookings.Name = "lblTotalBookings";
            this.lblTotalBookings.Size = new System.Drawing.Size(45, 46);
            this.lblTotalBookings.TabIndex = 1;
            this.lblTotalBookings.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(19, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Total Bookings";
            // 
            // btnAddReservation
            // 
            this.btnAddReservation.BackColor = System.Drawing.Color.Transparent;
            this.btnAddReservation.BorderColor = System.Drawing.Color.DimGray;
            this.btnAddReservation.BorderRadius = 8;
            this.btnAddReservation.BorderThickness = 1;
            this.btnAddReservation.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddReservation.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddReservation.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddReservation.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddReservation.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(43)))));
            this.btnAddReservation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddReservation.ForeColor = System.Drawing.Color.White;
            this.btnAddReservation.Location = new System.Drawing.Point(1167, 22);
            this.btnAddReservation.Name = "btnAddReservation";
            this.btnAddReservation.Size = new System.Drawing.Size(220, 47);
            this.btnAddReservation.TabIndex = 8;
            this.btnAddReservation.Text = "+  Add Reservation";
            // 
            // ucReservations
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.Controls.Add(this.guna2Panel1);
            this.Name = "ucReservations";
            this.Size = new System.Drawing.Size(1416, 895);
            this.guna2Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).EndInit();
            this.guna2Panel5.ResumeLayout(false);
            this.cardCancelled.ResumeLayout(false);
            this.cardCancelled.PerformLayout();
            this.cardConfirmed.ResumeLayout(false);
            this.cardConfirmed.PerformLayout();
            this.cardPending.ResumeLayout(false);
            this.cardPending.PerformLayout();
            this.cardTotalBookings.ResumeLayout(false);
            this.cardTotalBookings.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReservations;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel5;
        private Guna.UI2.WinForms.Guna2ComboBox cmbResStatusFilter;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchReservation;
        private Guna.UI2.WinForms.Guna2Panel cardCancelled;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblCancelledBookings;
        private System.Windows.Forms.Label label12;
        private Guna.UI2.WinForms.Guna2Panel cardConfirmed;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblConfirmedBookings;
        private System.Windows.Forms.Label label9;
        private Guna.UI2.WinForms.Guna2Panel cardPending;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPendingBookings;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2Panel cardTotalBookings;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTotalBookings;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Button btnAddReservation;
    }
}
