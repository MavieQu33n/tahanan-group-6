namespace TahananCMS
{
    partial class frmNewMaintenance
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
            this.label9 = new System.Windows.Forms.Label();
            this.cmbPlotID = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbSanctuary = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbWorkType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbPriority = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbAssigned = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtInstruction = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSaveMaintenance = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelMaintenance = new Guna.UI2.WinForms.Guna2Button();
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
            this.label1.Location = new System.Drawing.Point(28, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(376, 32);
            this.label1.TabIndex = 53;
            this.label1.Text = "Create Maintenance Request";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(278, 20);
            this.label2.TabIndex = 54;
            this.label2.Text = "Log a work order and assign it to staff.";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(162, 20);
            this.label3.TabIndex = 55;
            this.label3.Text = "PLOT ID / LOCATION";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(392, 105);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(182, 20);
            this.label4.TabIndex = 56;
            this.label4.Text = "SANCTUARY SECTION";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(39, 186);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 20);
            this.label5.TabIndex = 57;
            this.label5.Text = "WORK TYPE";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(392, 186);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(140, 20);
            this.label6.TabIndex = 58;
            this.label6.Text = "PRIORITY LEVEL";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(39, 266);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(200, 20);
            this.label7.TabIndex = 59;
            this.label7.Text = "ASSIGNED FIELD STAFF";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(30, 350);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(265, 20);
            this.label9.TabIndex = 61;
            this.label9.Text = "DETAILED WORK INSTRUCTIONS";
            // 
            // cmbPlotID
            // 
            this.cmbPlotID.BackColor = System.Drawing.Color.Transparent;
            this.cmbPlotID.BorderRadius = 8;
            this.cmbPlotID.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPlotID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPlotID.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPlotID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPlotID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPlotID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbPlotID.ItemHeight = 30;
            this.cmbPlotID.Location = new System.Drawing.Point(34, 132);
            this.cmbPlotID.Name = "cmbPlotID";
            this.cmbPlotID.Size = new System.Drawing.Size(311, 36);
            this.cmbPlotID.TabIndex = 72;
            // 
            // cmbSanctuary
            // 
            this.cmbSanctuary.BackColor = System.Drawing.Color.Transparent;
            this.cmbSanctuary.BorderRadius = 8;
            this.cmbSanctuary.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSanctuary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSanctuary.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSanctuary.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSanctuary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSanctuary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbSanctuary.ItemHeight = 30;
            this.cmbSanctuary.Location = new System.Drawing.Point(396, 132);
            this.cmbSanctuary.Name = "cmbSanctuary";
            this.cmbSanctuary.Size = new System.Drawing.Size(311, 36);
            this.cmbSanctuary.TabIndex = 73;
            // 
            // cmbWorkType
            // 
            this.cmbWorkType.BackColor = System.Drawing.Color.Transparent;
            this.cmbWorkType.BorderRadius = 8;
            this.cmbWorkType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbWorkType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWorkType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbWorkType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbWorkType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbWorkType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbWorkType.ItemHeight = 30;
            this.cmbWorkType.Location = new System.Drawing.Point(34, 209);
            this.cmbWorkType.Name = "cmbWorkType";
            this.cmbWorkType.Size = new System.Drawing.Size(311, 36);
            this.cmbWorkType.TabIndex = 74;
            // 
            // cmbPriority
            // 
            this.cmbPriority.BackColor = System.Drawing.Color.Transparent;
            this.cmbPriority.BorderRadius = 8;
            this.cmbPriority.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriority.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPriority.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPriority.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPriority.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbPriority.ItemHeight = 30;
            this.cmbPriority.Location = new System.Drawing.Point(396, 209);
            this.cmbPriority.Name = "cmbPriority";
            this.cmbPriority.Size = new System.Drawing.Size(311, 36);
            this.cmbPriority.TabIndex = 75;
            // 
            // cmbAssigned
            // 
            this.cmbAssigned.BackColor = System.Drawing.Color.Transparent;
            this.cmbAssigned.BorderRadius = 8;
            this.cmbAssigned.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbAssigned.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAssigned.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbAssigned.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbAssigned.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbAssigned.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbAssigned.ItemHeight = 30;
            this.cmbAssigned.Location = new System.Drawing.Point(43, 299);
            this.cmbAssigned.Name = "cmbAssigned";
            this.cmbAssigned.Size = new System.Drawing.Size(664, 36);
            this.cmbAssigned.TabIndex = 76;
            // 
            // txtInstruction
            // 
            this.txtInstruction.BorderRadius = 10;
            this.txtInstruction.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtInstruction.DefaultText = "";
            this.txtInstruction.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtInstruction.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtInstruction.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtInstruction.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtInstruction.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtInstruction.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtInstruction.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtInstruction.Location = new System.Drawing.Point(34, 375);
            this.txtInstruction.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtInstruction.Multiline = true;
            this.txtInstruction.Name = "txtInstruction";
            this.txtInstruction.PlaceholderText = "";
            this.txtInstruction.SelectedText = "";
            this.txtInstruction.Size = new System.Drawing.Size(677, 116);
            this.txtInstruction.TabIndex = 77;
            // 
            // btnSaveMaintenance
            // 
            this.btnSaveMaintenance.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveMaintenance.BorderColor = System.Drawing.Color.DimGray;
            this.btnSaveMaintenance.BorderRadius = 8;
            this.btnSaveMaintenance.BorderThickness = 1;
            this.btnSaveMaintenance.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveMaintenance.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveMaintenance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveMaintenance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSaveMaintenance.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(43)))));
            this.btnSaveMaintenance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveMaintenance.ForeColor = System.Drawing.Color.White;
            this.btnSaveMaintenance.Location = new System.Drawing.Point(439, 511);
            this.btnSaveMaintenance.Name = "btnSaveMaintenance";
            this.btnSaveMaintenance.Size = new System.Drawing.Size(268, 47);
            this.btnSaveMaintenance.TabIndex = 79;
            this.btnSaveMaintenance.Text = "Submit  maintenance order";
            // 
            // btnCancelMaintenance
            // 
            this.btnCancelMaintenance.BorderColor = System.Drawing.Color.DimGray;
            this.btnCancelMaintenance.BorderRadius = 8;
            this.btnCancelMaintenance.BorderThickness = 1;
            this.btnCancelMaintenance.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelMaintenance.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelMaintenance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancelMaintenance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancelMaintenance.FillColor = System.Drawing.Color.Gainsboro;
            this.btnCancelMaintenance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelMaintenance.ForeColor = System.Drawing.Color.Black;
            this.btnCancelMaintenance.Location = new System.Drawing.Point(224, 513);
            this.btnCancelMaintenance.Name = "btnCancelMaintenance";
            this.btnCancelMaintenance.Size = new System.Drawing.Size(180, 45);
            this.btnCancelMaintenance.TabIndex = 78;
            this.btnCancelMaintenance.Text = "Cancel";
            // 
            // frmNewMaintenance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(760, 581);
            this.Controls.Add(this.btnSaveMaintenance);
            this.Controls.Add(this.btnCancelMaintenance);
            this.Controls.Add(this.txtInstruction);
            this.Controls.Add(this.cmbAssigned);
            this.Controls.Add(this.cmbPriority);
            this.Controls.Add(this.cmbWorkType);
            this.Controls.Add(this.cmbSanctuary);
            this.Controls.Add(this.cmbPlotID);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmNewMaintenance";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmNewMaintenance";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2ComboBox cmbAssigned;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPriority;
        private Guna.UI2.WinForms.Guna2ComboBox cmbWorkType;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSanctuary;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPlotID;
        private Guna.UI2.WinForms.Guna2TextBox txtInstruction;
        private Guna.UI2.WinForms.Guna2Button btnSaveMaintenance;
        private Guna.UI2.WinForms.Guna2Button btnCancelMaintenance;
    }
}