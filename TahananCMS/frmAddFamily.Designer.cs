namespace TahananCMS
{
    partial class frmAddFamily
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
            this.label10 = new System.Windows.Forms.Label();
            this.txtEstateName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPrimaryRep = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtFamContact = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtFamEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtLinkPlot = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtFamNotes = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSaveFam = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelFam = new Guna.UI2.WinForms.Guna2Button();
            this.txtFamAddress = new Guna.UI2.WinForms.Guna2TextBox();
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
            this.label1.Location = new System.Drawing.Point(28, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(405, 32);
            this.label1.TabIndex = 52;
            this.label1.Text = "Add Family & Ownership Record";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(356, 20);
            this.label2.TabIndex = 53;
            this.label2.Text = "Register a family dossier and its land title records.";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 124);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 20);
            this.label3.TabIndex = 54;
            this.label3.Text = "Family & Estate Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(21, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(173, 20);
            this.label4.TabIndex = 55;
            this.label4.Text = "Primary Representative";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(383, 201);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(125, 20);
            this.label5.TabIndex = 56;
            this.label5.Text = "Contact Number";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(21, 277);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 20);
            this.label6.TabIndex = 57;
            this.label6.Text = "Email Address";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(21, 525);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(51, 20);
            this.label7.TabIndex = 58;
            this.label7.Text = "Notes";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(21, 356);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(230, 20);
            this.label8.TabIndex = 59;
            this.label8.Text = "Registered Residence Address";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(21, 434);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(278, 20);
            this.label10.TabIndex = 61;
            this.label10.Text = "Link Plot IDS (COMMA-SEPARATED)";
            // 
            // txtEstateName
            // 
            this.txtEstateName.BorderRadius = 10;
            this.txtEstateName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEstateName.DefaultText = "";
            this.txtEstateName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtEstateName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtEstateName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEstateName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEstateName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEstateName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEstateName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEstateName.Location = new System.Drawing.Point(25, 149);
            this.txtEstateName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtEstateName.Name = "txtEstateName";
            this.txtEstateName.PlaceholderText = "";
            this.txtEstateName.SelectedText = "";
            this.txtEstateName.Size = new System.Drawing.Size(668, 37);
            this.txtEstateName.TabIndex = 63;
            // 
            // txtPrimaryRep
            // 
            this.txtPrimaryRep.BorderRadius = 10;
            this.txtPrimaryRep.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPrimaryRep.DefaultText = "";
            this.txtPrimaryRep.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPrimaryRep.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPrimaryRep.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPrimaryRep.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPrimaryRep.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPrimaryRep.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPrimaryRep.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPrimaryRep.Location = new System.Drawing.Point(25, 226);
            this.txtPrimaryRep.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPrimaryRep.Name = "txtPrimaryRep";
            this.txtPrimaryRep.PlaceholderText = "";
            this.txtPrimaryRep.SelectedText = "";
            this.txtPrimaryRep.Size = new System.Drawing.Size(314, 37);
            this.txtPrimaryRep.TabIndex = 64;
            // 
            // txtFamContact
            // 
            this.txtFamContact.BorderRadius = 10;
            this.txtFamContact.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFamContact.DefaultText = "";
            this.txtFamContact.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFamContact.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFamContact.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFamContact.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFamContact.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFamContact.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFamContact.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFamContact.Location = new System.Drawing.Point(379, 226);
            this.txtFamContact.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFamContact.Name = "txtFamContact";
            this.txtFamContact.PlaceholderText = "";
            this.txtFamContact.SelectedText = "";
            this.txtFamContact.Size = new System.Drawing.Size(314, 37);
            this.txtFamContact.TabIndex = 65;
            // 
            // txtFamEmail
            // 
            this.txtFamEmail.BorderRadius = 10;
            this.txtFamEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFamEmail.DefaultText = "";
            this.txtFamEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFamEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFamEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFamEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFamEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFamEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFamEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFamEmail.Location = new System.Drawing.Point(25, 302);
            this.txtFamEmail.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFamEmail.Name = "txtFamEmail";
            this.txtFamEmail.PlaceholderText = "";
            this.txtFamEmail.SelectedText = "";
            this.txtFamEmail.Size = new System.Drawing.Size(668, 37);
            this.txtFamEmail.TabIndex = 66;
            // 
            // txtLinkPlot
            // 
            this.txtLinkPlot.BorderRadius = 10;
            this.txtLinkPlot.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLinkPlot.DefaultText = "";
            this.txtLinkPlot.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtLinkPlot.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtLinkPlot.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLinkPlot.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLinkPlot.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLinkPlot.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLinkPlot.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLinkPlot.Location = new System.Drawing.Point(25, 469);
            this.txtLinkPlot.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtLinkPlot.Name = "txtLinkPlot";
            this.txtLinkPlot.PlaceholderText = "";
            this.txtLinkPlot.SelectedText = "";
            this.txtLinkPlot.Size = new System.Drawing.Size(655, 37);
            this.txtLinkPlot.TabIndex = 71;
            // 
            // txtFamNotes
            // 
            this.txtFamNotes.BorderRadius = 10;
            this.txtFamNotes.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFamNotes.DefaultText = "";
            this.txtFamNotes.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFamNotes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFamNotes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFamNotes.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFamNotes.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFamNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFamNotes.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFamNotes.Location = new System.Drawing.Point(16, 550);
            this.txtFamNotes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFamNotes.Multiline = true;
            this.txtFamNotes.Name = "txtFamNotes";
            this.txtFamNotes.PlaceholderText = "";
            this.txtFamNotes.SelectedText = "";
            this.txtFamNotes.Size = new System.Drawing.Size(677, 116);
            this.txtFamNotes.TabIndex = 73;
            // 
            // btnSaveFam
            // 
            this.btnSaveFam.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveFam.BorderColor = System.Drawing.Color.DimGray;
            this.btnSaveFam.BorderRadius = 8;
            this.btnSaveFam.BorderThickness = 1;
            this.btnSaveFam.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveFam.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveFam.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveFam.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSaveFam.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(43)))));
            this.btnSaveFam.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveFam.ForeColor = System.Drawing.Color.White;
            this.btnSaveFam.Location = new System.Drawing.Point(485, 705);
            this.btnSaveFam.Name = "btnSaveFam";
            this.btnSaveFam.Size = new System.Drawing.Size(208, 47);
            this.btnSaveFam.TabIndex = 75;
            this.btnSaveFam.Text = "Add Family Profile";
            // 
            // btnCancelFam
            // 
            this.btnCancelFam.BorderColor = System.Drawing.Color.DimGray;
            this.btnCancelFam.BorderRadius = 8;
            this.btnCancelFam.BorderThickness = 1;
            this.btnCancelFam.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelFam.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelFam.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancelFam.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancelFam.FillColor = System.Drawing.Color.Gainsboro;
            this.btnCancelFam.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelFam.ForeColor = System.Drawing.Color.Black;
            this.btnCancelFam.Location = new System.Drawing.Point(253, 705);
            this.btnCancelFam.Name = "btnCancelFam";
            this.btnCancelFam.Size = new System.Drawing.Size(180, 45);
            this.btnCancelFam.TabIndex = 74;
            this.btnCancelFam.Text = "Cancel";
            // 
            // txtFamAddress
            // 
            this.txtFamAddress.BorderRadius = 10;
            this.txtFamAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFamAddress.DefaultText = "";
            this.txtFamAddress.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFamAddress.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFamAddress.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFamAddress.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFamAddress.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFamAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFamAddress.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFamAddress.Location = new System.Drawing.Point(25, 392);
            this.txtFamAddress.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFamAddress.Name = "txtFamAddress";
            this.txtFamAddress.PlaceholderText = "";
            this.txtFamAddress.SelectedText = "";
            this.txtFamAddress.Size = new System.Drawing.Size(655, 37);
            this.txtFamAddress.TabIndex = 76;
            // 
            // frmAddFamily
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(744, 764);
            this.Controls.Add(this.txtFamAddress);
            this.Controls.Add(this.btnSaveFam);
            this.Controls.Add(this.btnCancelFam);
            this.Controls.Add(this.txtFamNotes);
            this.Controls.Add(this.txtLinkPlot);
            this.Controls.Add(this.txtFamEmail);
            this.Controls.Add(this.txtFamContact);
            this.Controls.Add(this.txtPrimaryRep);
            this.Controls.Add(this.txtEstateName);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmAddFamily";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAddFamily";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txtPrimaryRep;
        private Guna.UI2.WinForms.Guna2TextBox txtEstateName;
        private Guna.UI2.WinForms.Guna2TextBox txtFamEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtFamContact;
        private Guna.UI2.WinForms.Guna2TextBox txtLinkPlot;
        private Guna.UI2.WinForms.Guna2TextBox txtFamNotes;
        private Guna.UI2.WinForms.Guna2Button btnSaveFam;
        private Guna.UI2.WinForms.Guna2Button btnCancelFam;
        private Guna.UI2.WinForms.Guna2TextBox txtFamAddress;
    }
}