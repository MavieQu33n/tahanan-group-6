namespace TahananCMS
{
    partial class frmRecordPayment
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
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtPayer = new Guna.UI2.WinForms.Guna2TextBox();
            this.numAmount = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.cmbTarget = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbPayment = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtParticulars = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSaveRecord = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelRecord = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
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
            this.label1.Location = new System.Drawing.Point(23, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(396, 32);
            this.label1.TabIndex = 54;
            this.label1.Text = "Record Payment Issue Receipt";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(394, 20);
            this.label2.TabIndex = 55;
            this.label2.Text = "Capture paymet details and generate an official receipt";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 131);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(174, 20);
            this.label3.TabIndex = 56;
            this.label3.Text = "PAYER CLIENT NAME";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(382, 121);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(139, 20);
            this.label4.TabIndex = 57;
            this.label4.Text = "TARGET PLOT ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(37, 222);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 20);
            this.label5.TabIndex = 58;
            this.label5.Text = "AMOUNT PAID (₱)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(382, 222);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(165, 20);
            this.label6.TabIndex = 59;
            this.label6.Text = "PAYMENT CHANNEL";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(25, 315);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(292, 20);
            this.label7.TabIndex = 60;
            this.label7.Text = "PAYMENT PURPOSE / PARTICULARS";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(37, 522);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(616, 20);
            this.label8.TabIndex = 61;
            this.label8.Text = "An official receipt number will be generated afther the payment is succesfully re" +
    "corded.";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(37, 502);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(155, 20);
            this.label9.TabIndex = 62;
            this.label9.Text = "OFFICIAL RECEIPT";
            // 
            // txtPayer
            // 
            this.txtPayer.BorderRadius = 10;
            this.txtPayer.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPayer.DefaultText = "";
            this.txtPayer.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPayer.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPayer.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPayer.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPayer.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPayer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPayer.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPayer.Location = new System.Drawing.Point(29, 156);
            this.txtPayer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPayer.Name = "txtPayer";
            this.txtPayer.PlaceholderText = "";
            this.txtPayer.SelectedText = "";
            this.txtPayer.Size = new System.Drawing.Size(305, 37);
            this.txtPayer.TabIndex = 63;
            // 
            // numAmount
            // 
            this.numAmount.BackColor = System.Drawing.Color.Transparent;
            this.numAmount.BorderRadius = 8;
            this.numAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numAmount.Location = new System.Drawing.Point(29, 252);
            this.numAmount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numAmount.Name = "numAmount";
            this.numAmount.Size = new System.Drawing.Size(305, 37);
            this.numAmount.TabIndex = 64;
            this.numAmount.UpDownButtonFillColor = System.Drawing.Color.Gray;
            // 
            // cmbTarget
            // 
            this.cmbTarget.BackColor = System.Drawing.Color.Transparent;
            this.cmbTarget.BorderRadius = 8;
            this.cmbTarget.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTarget.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbTarget.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbTarget.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbTarget.ItemHeight = 30;
            this.cmbTarget.Location = new System.Drawing.Point(386, 157);
            this.cmbTarget.Name = "cmbTarget";
            this.cmbTarget.Size = new System.Drawing.Size(317, 36);
            this.cmbTarget.TabIndex = 65;
            // 
            // cmbPayment
            // 
            this.cmbPayment.BackColor = System.Drawing.Color.Transparent;
            this.cmbPayment.BorderRadius = 8;
            this.cmbPayment.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayment.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPayment.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPayment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbPayment.ItemHeight = 30;
            this.cmbPayment.Location = new System.Drawing.Point(386, 253);
            this.cmbPayment.Name = "cmbPayment";
            this.cmbPayment.Size = new System.Drawing.Size(317, 36);
            this.cmbPayment.TabIndex = 66;
            // 
            // txtParticulars
            // 
            this.txtParticulars.BorderRadius = 10;
            this.txtParticulars.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtParticulars.DefaultText = "";
            this.txtParticulars.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtParticulars.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtParticulars.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtParticulars.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtParticulars.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtParticulars.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtParticulars.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtParticulars.Location = new System.Drawing.Point(29, 340);
            this.txtParticulars.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtParticulars.Multiline = true;
            this.txtParticulars.Name = "txtParticulars";
            this.txtParticulars.PlaceholderText = "";
            this.txtParticulars.SelectedText = "";
            this.txtParticulars.Size = new System.Drawing.Size(677, 116);
            this.txtParticulars.TabIndex = 67;
            // 
            // btnSaveRecord
            // 
            this.btnSaveRecord.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveRecord.BorderColor = System.Drawing.Color.DimGray;
            this.btnSaveRecord.BorderRadius = 8;
            this.btnSaveRecord.BorderThickness = 1;
            this.btnSaveRecord.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveRecord.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveRecord.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveRecord.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSaveRecord.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(43)))));
            this.btnSaveRecord.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveRecord.ForeColor = System.Drawing.Color.White;
            this.btnSaveRecord.Location = new System.Drawing.Point(464, 615);
            this.btnSaveRecord.Name = "btnSaveRecord";
            this.btnSaveRecord.Size = new System.Drawing.Size(242, 47);
            this.btnSaveRecord.TabIndex = 69;
            this.btnSaveRecord.Text = "Record Issue Receipt";
            // 
            // btnCancelRecord
            // 
            this.btnCancelRecord.BorderColor = System.Drawing.Color.DimGray;
            this.btnCancelRecord.BorderRadius = 8;
            this.btnCancelRecord.BorderThickness = 1;
            this.btnCancelRecord.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelRecord.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelRecord.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancelRecord.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancelRecord.FillColor = System.Drawing.Color.Gainsboro;
            this.btnCancelRecord.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelRecord.ForeColor = System.Drawing.Color.Black;
            this.btnCancelRecord.Location = new System.Drawing.Point(213, 615);
            this.btnCancelRecord.Name = "btnCancelRecord";
            this.btnCancelRecord.Size = new System.Drawing.Size(180, 45);
            this.btnCancelRecord.TabIndex = 68;
            this.btnCancelRecord.Text = "Cancel";
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Separator1.FillColor = System.Drawing.Color.Silver;
            this.guna2Separator1.FillThickness = 2;
            this.guna2Separator1.Location = new System.Drawing.Point(24, 91);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(710, 31);
            this.guna2Separator1.TabIndex = 70;
            // 
            // frmRecordPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(746, 704);
            this.Controls.Add(this.guna2Separator1);
            this.Controls.Add(this.btnSaveRecord);
            this.Controls.Add(this.btnCancelRecord);
            this.Controls.Add(this.txtParticulars);
            this.Controls.Add(this.cmbPayment);
            this.Controls.Add(this.cmbTarget);
            this.Controls.Add(this.numAmount);
            this.Controls.Add(this.txtPayer);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmRecordPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmRecordPayment";
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txtPayer;
        private Guna.UI2.WinForms.Guna2NumericUpDown numAmount;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPayment;
        private Guna.UI2.WinForms.Guna2ComboBox cmbTarget;
        private Guna.UI2.WinForms.Guna2TextBox txtParticulars;
        private Guna.UI2.WinForms.Guna2Button btnSaveRecord;
        private Guna.UI2.WinForms.Guna2Button btnCancelRecord;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
    }
}