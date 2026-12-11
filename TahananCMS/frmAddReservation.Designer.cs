namespace TahananCMS
{
    partial class frmAddReservation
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
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtApplicantName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtContact = new Guna.UI2.WinForms.Guna2TextBox();
            this.numDepositAmount = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.cmbPlot = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtResNotes = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSaveRes = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelRes = new Guna.UI2.WinForms.Guna2Button();
            this.cmbHold = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.numTotalPlotCost = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numDepositAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTotalPlotCost)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 20;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(221, 32);
            this.label1.TabIndex = 51;
            this.label1.Text = "Add Reservation";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(365, 20);
            this.label2.TabIndex = 52;
            this.label2.Text = "Hold a plot for an applicant and record the deposit.";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 137);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(190, 20);
            this.label3.TabIndex = 53;
            this.label3.Text = "APPLICANT FULL NAME";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 298);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(179, 20);
            this.label4.TabIndex = 54;
            this.label4.Text = "SELECT BURIAL PLOT";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(380, 216);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(142, 20);
            this.label5.TabIndex = 55;
            this.label5.Text = "EMAIL ADDRESS";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(17, 216);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(157, 20);
            this.label6.TabIndex = 56;
            this.label6.Text = "CONTACT NUMBER";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(20, 466);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(197, 20);
            this.label10.TabIndex = 60;
            this.label10.Text = "APPLICATION REMARKS";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(380, 298);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(149, 20);
            this.label11.TabIndex = 61;
            this.label11.Text = "HOLDING PERIOD";
            // 
            // txtApplicantName
            // 
            this.txtApplicantName.BorderRadius = 10;
            this.txtApplicantName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtApplicantName.DefaultText = "";
            this.txtApplicantName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtApplicantName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtApplicantName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtApplicantName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtApplicantName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtApplicantName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtApplicantName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtApplicantName.Location = new System.Drawing.Point(21, 162);
            this.txtApplicantName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtApplicantName.Name = "txtApplicantName";
            this.txtApplicantName.PlaceholderText = "";
            this.txtApplicantName.SelectedText = "";
            this.txtApplicantName.Size = new System.Drawing.Size(706, 37);
            this.txtApplicantName.TabIndex = 62;
            // 
            // txtContact
            // 
            this.txtContact.BorderRadius = 10;
            this.txtContact.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtContact.DefaultText = "";
            this.txtContact.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtContact.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtContact.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtContact.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtContact.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtContact.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtContact.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtContact.Location = new System.Drawing.Point(24, 241);
            this.txtContact.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtContact.Name = "txtContact";
            this.txtContact.PlaceholderText = "";
            this.txtContact.SelectedText = "";
            this.txtContact.Size = new System.Drawing.Size(305, 37);
            this.txtContact.TabIndex = 64;
            // 
            // numDepositAmount
            // 
            this.numDepositAmount.BackColor = System.Drawing.Color.Transparent;
            this.numDepositAmount.BorderRadius = 8;
            this.numDepositAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numDepositAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numDepositAmount.Location = new System.Drawing.Point(21, 404);
            this.numDepositAmount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numDepositAmount.Name = "numDepositAmount";
            this.numDepositAmount.Size = new System.Drawing.Size(305, 37);
            this.numDepositAmount.TabIndex = 68;
            this.numDepositAmount.UpDownButtonFillColor = System.Drawing.Color.Gray;
            // 
            // cmbPlot
            // 
            this.cmbPlot.BackColor = System.Drawing.Color.Transparent;
            this.cmbPlot.BorderRadius = 8;
            this.cmbPlot.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPlot.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPlot.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPlot.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPlot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbPlot.ItemHeight = 30;
            this.cmbPlot.Location = new System.Drawing.Point(21, 321);
            this.cmbPlot.Name = "cmbPlot";
            this.cmbPlot.Size = new System.Drawing.Size(308, 36);
            this.cmbPlot.TabIndex = 69;
            // 
            // txtResNotes
            // 
            this.txtResNotes.BorderRadius = 10;
            this.txtResNotes.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtResNotes.DefaultText = "";
            this.txtResNotes.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtResNotes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtResNotes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtResNotes.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtResNotes.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtResNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtResNotes.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtResNotes.Location = new System.Drawing.Point(21, 491);
            this.txtResNotes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtResNotes.Multiline = true;
            this.txtResNotes.Name = "txtResNotes";
            this.txtResNotes.PlaceholderText = "";
            this.txtResNotes.SelectedText = "";
            this.txtResNotes.Size = new System.Drawing.Size(677, 116);
            this.txtResNotes.TabIndex = 70;
            // 
            // btnSaveRes
            // 
            this.btnSaveRes.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveRes.BorderColor = System.Drawing.Color.DimGray;
            this.btnSaveRes.BorderRadius = 8;
            this.btnSaveRes.BorderThickness = 1;
            this.btnSaveRes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveRes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveRes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveRes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSaveRes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(43)))));
            this.btnSaveRes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveRes.ForeColor = System.Drawing.Color.White;
            this.btnSaveRes.Location = new System.Drawing.Point(509, 643);
            this.btnSaveRes.Name = "btnSaveRes";
            this.btnSaveRes.Size = new System.Drawing.Size(208, 47);
            this.btnSaveRes.TabIndex = 72;
            this.btnSaveRes.Text = "Add Plot";
            // 
            // btnCancelRes
            // 
            this.btnCancelRes.BorderColor = System.Drawing.Color.DimGray;
            this.btnCancelRes.BorderRadius = 8;
            this.btnCancelRes.BorderThickness = 1;
            this.btnCancelRes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelRes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelRes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancelRes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancelRes.FillColor = System.Drawing.Color.Gainsboro;
            this.btnCancelRes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelRes.ForeColor = System.Drawing.Color.Black;
            this.btnCancelRes.Location = new System.Drawing.Point(277, 643);
            this.btnCancelRes.Name = "btnCancelRes";
            this.btnCancelRes.Size = new System.Drawing.Size(180, 45);
            this.btnCancelRes.TabIndex = 71;
            this.btnCancelRes.Text = "Cancel";
            // 
            // cmbHold
            // 
            this.cmbHold.BackColor = System.Drawing.Color.Transparent;
            this.cmbHold.BorderRadius = 8;
            this.cmbHold.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbHold.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHold.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbHold.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbHold.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbHold.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbHold.ItemHeight = 30;
            this.cmbHold.Location = new System.Drawing.Point(384, 321);
            this.cmbHold.Name = "cmbHold";
            this.cmbHold.Size = new System.Drawing.Size(333, 36);
            this.cmbHold.TabIndex = 74;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 379);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(184, 20);
            this.label7.TabIndex = 75;
            this.label7.Text = "INITIAL DEPOSIT (PHP)";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(380, 379);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(150, 20);
            this.label9.TabIndex = 76;
            this.label9.Text = "TOTAL PLOT COST";
            // 
            // numTotalPlotCost
            // 
            this.numTotalPlotCost.BackColor = System.Drawing.Color.Transparent;
            this.numTotalPlotCost.BorderRadius = 8;
            this.numTotalPlotCost.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numTotalPlotCost.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numTotalPlotCost.Location = new System.Drawing.Point(384, 404);
            this.numTotalPlotCost.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numTotalPlotCost.Name = "numTotalPlotCost";
            this.numTotalPlotCost.Size = new System.Drawing.Size(305, 37);
            this.numTotalPlotCost.TabIndex = 77;
            this.numTotalPlotCost.UpDownButtonFillColor = System.Drawing.Color.Gray;
            // 
            // txtEmail
            // 
            this.txtEmail.BorderRadius = 10;
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmail.Location = new System.Drawing.Point(384, 241);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(343, 37);
            this.txtEmail.TabIndex = 78;
            // 
            // frmAddReservation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(769, 734);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.numTotalPlotCost);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cmbHold);
            this.Controls.Add(this.btnSaveRes);
            this.Controls.Add(this.btnCancelRes);
            this.Controls.Add(this.txtResNotes);
            this.Controls.Add(this.cmbPlot);
            this.Controls.Add(this.numDepositAmount);
            this.Controls.Add(this.txtContact);
            this.Controls.Add(this.txtApplicantName);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmAddReservation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAddReservation";
            ((System.ComponentModel.ISupportInitialize)(this.numDepositAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTotalPlotCost)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txtContact;
        private Guna.UI2.WinForms.Guna2TextBox txtApplicantName;
        private Guna.UI2.WinForms.Guna2NumericUpDown numDepositAmount;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPlot;
        private Guna.UI2.WinForms.Guna2TextBox txtResNotes;
        private Guna.UI2.WinForms.Guna2Button btnSaveRes;
        private Guna.UI2.WinForms.Guna2Button btnCancelRes;
        private Guna.UI2.WinForms.Guna2NumericUpDown numTotalPlotCost;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private Guna.UI2.WinForms.Guna2ComboBox cmbHold;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
    }
}