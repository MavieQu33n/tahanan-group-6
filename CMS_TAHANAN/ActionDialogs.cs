using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CMS_TAHANAN.Patterns;

namespace CMS_TAHANAN
{
	public static class ActionDialogs
	{
		public static bool ShowEmployeeSignInDialog(TahananSystemFacade facade)
		{
			using (Form dlg = new Form
			{
				Text = "TAHANAN — Authorized Employee Portal",
				Size = new Size(1060, 620),
				StartPosition = FormStartPosition.CenterScreen,
				FormBorderStyle = FormBorderStyle.FixedSingle,
				MaximizeBox = false,
				BackColor = Color.FromArgb(247, 245, 240),
				Font = new Font("Segoe UI", 9.5F)
			})
			{
				// LEFT FOREST-GREEN BRAND PANEL
				Panel pnlLeft = new Panel { Dock = DockStyle.Left, Width = 430, BackColor = Color.FromArgb(17, 49, 39) };
				pnlLeft.Controls.Add(new Label { Text = "TAHANAN", Left = 42, Top = 38, AutoSize = true, ForeColor = Color.FromArgb(245, 242, 235), Font = new Font("Georgia", 16F, FontStyle.Bold) });
				pnlLeft.Controls.Add(new Label { Text = "CEMETERY MANAGEMENT SYSTEM", Left = 44, Top = 68, AutoSize = true, ForeColor = Color.FromArgb(145, 190, 173), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
				pnlLeft.Controls.Add(new Label { Text = "“Simplifying every record, plot,\nand service—so caring for our\nsanctuary comes with ease.”", Left = 42, Top = 215, Width = 350, Height = 140, ForeColor = Color.FromArgb(242, 239, 232), Font = new Font("Georgia", 16.5F, FontStyle.Italic) });
				pnlLeft.Controls.Add(new Label { Text = "Preserving memories, one record at a time.", Left = 42, Top = 535, AutoSize = true, ForeColor = Color.FromArgb(145, 190, 173), Font = new Font("Georgia", 8.5F, FontStyle.Italic) });
				pnlLeft.Controls.Add(new Label { Text = "Davao City", Left = 325, Top = 535, AutoSize = true, ForeColor = Color.FromArgb(145, 190, 173), Font = new Font("Segoe UI", 8.5F) });
				dlg.Controls.Add(pnlLeft);

				// RIGHT WARM-CREAM SIGN IN CARD
				Panel pnlCard = new Panel { Left = 545, Top = 110, Width = 380, Height = 375, BackColor = Color.FromArgb(239, 236, 228) };
				pnlCard.Controls.Add(new Label { Text = "Authorized Employee Portal", Left = 32, Top = 28, AutoSize = true, ForeColor = Color.FromArgb(40, 88, 63), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
				pnlCard.Controls.Add(new Label { Text = "Staff Sign In", Left = 30, Top = 48, AutoSize = true, ForeColor = Color.FromArgb(22, 36, 29), Font = new Font("Georgia", 18F, FontStyle.Bold) });
				pnlCard.Controls.Add(new Label { Text = "Enter your assigned Employee ID, work email, and\npasscode to sign in.", Left = 32, Top = 84, Width = 320, Height = 36, ForeColor = Color.FromArgb(95, 105, 98), Font = new Font("Segoe UI", 8.5F) });

				pnlCard.Controls.Add(new Label { Text = "EMPLOYEE ID", Left = 32, Top = 132, AutoSize = true, ForeColor = Color.FromArgb(75, 85, 78), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
				TextBox txtEmpNo = new TextBox { Left = 32, Top = 150, Width = 148, Text = "EMP-001", BackColor = Color.FromArgb(249, 248, 245) };
				pnlCard.Controls.Add(txtEmpNo);

				pnlCard.Controls.Add(new Label { Text = "EMPLOYEE PASSCODE", Left = 196, Top = 132, AutoSize = true, ForeColor = Color.FromArgb(75, 85, 78), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
				TextBox txtPass = new TextBox { Left = 196, Top = 150, Width = 152, Text = "admin123", UseSystemPasswordChar = true, BackColor = Color.FromArgb(249, 248, 245) };
				pnlCard.Controls.Add(txtPass);

				pnlCard.Controls.Add(new Label { Text = "WORK EMAIL", Left = 32, Top = 188, AutoSize = true, ForeColor = Color.FromArgb(75, 85, 78), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
				TextBox txtEmail = new TextBox { Left = 32, Top = 206, Width = 316, Text = "admin@tahanan.local", BackColor = Color.FromArgb(249, 248, 245) };
				pnlCard.Controls.Add(txtEmail);

				Button btnLogin = new Button { Text = "Sign In", Left = 32, Top = 250, Width = 316, Height = 38, BackColor = Color.FromArgb(17, 49, 39), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnLogin.FlatAppearance.BorderSize = 0;
				btnLogin.Click += (s, e) =>
				{
					try
					{
						if (facade.AuthenticateEmployee(txtEmpNo.Text, txtEmail.Text, txtPass.Text)) { dlg.DialogResult = DialogResult.OK; dlg.Close(); }
						else MessageBox.Show("Invalid Employee ID, Work Email, or Passcode.", "Employee Allowlist Enforced", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					}
					catch (Exception ex) { MessageBox.Show("Login Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
				};
				pnlCard.Controls.Add(btnLogin);

				pnlCard.Controls.Add(new Label { Text = "Employee Allowlist Enforced", Left = 32, Top = 315, AutoSize = true, ForeColor = Color.FromArgb(115, 125, 118), Font = new Font("Segoe UI", 7.5F) });
				pnlCard.Controls.Add(new Label { Text = "Davao · PHT (UTC+8)", Left = 248, Top = 315, AutoSize = true, ForeColor = Color.FromArgb(115, 125, 118), Font = new Font("Segoe UI", 7.5F) });

				dlg.Controls.Add(pnlCard);
				dlg.AcceptButton = btnLogin;
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}


		public static bool ShowNewReservationDialog(TahananSystemFacade facade)
		{
			DataTable availPlots = facade.GetAvailablePlots();
			if (availPlots.Rows.Count == 0) { MessageBox.Show("No available plots left to reserve.", "TAHANAN", MessageBoxButtons.OK, MessageBoxIcon.Information); return false; }

			using (Form dlg = CreateStyledForm("New Plot Reservation", 380))
			{
				ComboBox cboPlot = AddComboField(dlg, "Select Available Plot:", availPlots, "display_text", "plot_id", 20);
				TextBox txtName = AddTextField(dlg, "Applicant Full Name:", 75);
				TextBox txtPhone = AddTextField(dlg, "Contact Phone:", 130);
				TextBox txtDays = AddTextField(dlg, "Holding Period (Days):", 185, "7");
				TextBox txtDeposit = AddTextField(dlg, "Initial Deposit (₱):", 240, "10000");

				Button btnSave = CreateSaveButton("Confirm Reservation", 300);
				btnSave.Click += (s, e) =>
				{
					if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text)) { MessageBox.Show("Enter applicant name and phone.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
					try
					{
						string receiptNo = facade.ReservePlotWithDeposit(Convert.ToInt32(cboPlot.SelectedValue), txtName.Text.Trim(), txtPhone.Text.Trim(), int.Parse(txtDays.Text), decimal.Parse(txtDeposit.Text), 1);
						MessageBox.Show($"Reservation Confirmed!\nOfficial Receipt: {receiptNo}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK; dlg.Close();
					}
					catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
				};
				dlg.Controls.Add(btnSave);
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}

		public static bool ShowRecordPaymentDialog(TahananSystemFacade facade)
		{
			using (Form dlg = CreateStyledForm("Record Payment & Official Receipt", 350))
			{
				ComboBox cboPlot = AddComboField(dlg, "Select Plot:", facade.GetAllPlotsLookup(), "display_text", "plot_id", 20);
				TextBox txtPayer = AddTextField(dlg, "Payer Full Name:", 75);
				TextBox txtPurpose = AddTextField(dlg, "Payment Purpose:", 130, "Full Plot Purchase");
				TextBox txtAmount = AddTextField(dlg, "Amount Paid (₱):", 185, "45000");

				Button btnSave = CreateSaveButton("Save Payment & Issue Receipt", 250);
				btnSave.Click += (s, e) =>
				{
					if (string.IsNullOrWhiteSpace(txtPayer.Text)) { MessageBox.Show("Enter payer full name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
					try
					{
						string receiptNo = facade.ProcessPayment(Convert.ToInt32(cboPlot.SelectedValue), txtPayer.Text.Trim(), 1, txtPurpose.Text.Trim(), decimal.Parse(txtAmount.Text));
						MessageBox.Show($"Payment Recorded!\nOfficial Receipt: {receiptNo}", "Receipt Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK; dlg.Close();
					}
					catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
				};
				dlg.Controls.Add(btnSave);
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}

		public static bool ShowAddPlotDialog(TahananSystemFacade facade)
		{
			using (Form dlg = CreateStyledForm("Add New Burial Plot", 380))
			{
				TextBox txtCode = AddTextField(dlg, "Plot Code (e.g. SEC-A-004):", 20, "SEC-A-004");
				ComboBox cboSec = AddComboField(dlg, "Cemetery Section:", facade.GetSectionsLookup(), "section_name", "section_id", 75);
				ComboBox cboCls = AddComboField(dlg, "Grave Classification:", facade.GetClassificationsLookup(), "classification_name", "classification_id", 130);
				TextBox txtGrid = AddTextField(dlg, "Grid Position (e.g. A1-04):", 185, "A1-04");
				TextBox txtPrice = AddTextField(dlg, "Official Price (₱):", 240, "45000");

				Button btnSave = CreateSaveButton("Save Burial Plot", 300);
				btnSave.Click += (s, e) =>
				{
					try
					{
						facade.AddNewBurialPlot(txtCode.Text, Convert.ToInt32(cboSec.SelectedValue), Convert.ToInt32(cboCls.SelectedValue), txtGrid.Text, decimal.Parse(txtPrice.Text));
						MessageBox.Show($"Plot {txtCode.Text.ToUpper()} added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK; dlg.Close();
					}
					catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
				};
				dlg.Controls.Add(btnSave);
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}

		public static bool ShowRegisterFamilyDeedDialog(TahananSystemFacade facade)
		{
			DataTable availPlots = facade.GetAvailablePlots();
			if (availPlots.Rows.Count == 0) { MessageBox.Show("No available plots left.", "TAHANAN", MessageBoxButtons.OK, MessageBoxIcon.Information); return false; }

			using (Form dlg = CreateStyledForm("Register Family & Issue Deed of Sale", 380))
			{
				TextBox txtFam = AddTextField(dlg, "Family / Buyer Name:", 20);
				TextBox txtPhone = AddTextField(dlg, "Primary Representative Phone:", 75);
				TextBox txtAddr = AddTextField(dlg, "Davao City Address:", 130, "Buhangin, Davao City");
				ComboBox cboPlot = AddComboField(dlg, "Assign Available Plot:", availPlots, "display_text", "plot_id", 185);
				TextBox txtPrice = AddTextField(dlg, "Deed Purchase Price (₱):", 240, "45000");

				Button btnSave = CreateSaveButton("Register & Generate Deed of Sale", 300);
				btnSave.Click += (s, e) =>
				{
					if (string.IsNullOrWhiteSpace(txtFam.Text)) { MessageBox.Show("Enter family name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
					try
					{
						string deedNo = facade.RegisterFamilyAndIssueDeed(txtFam.Text, txtPhone.Text, txtAddr.Text, Convert.ToInt32(cboPlot.SelectedValue), decimal.Parse(txtPrice.Text));
						MessageBox.Show($"Ownership Registered!\nPhilippine Deed of Sale Issued: {deedNo}", "Deed Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK; dlg.Close();
					}
					catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
				};
				dlg.Controls.Add(btnSave);
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}

		public static bool ShowCreateMaintenanceDialog(TahananSystemFacade facade)
		{
			using (Form dlg = CreateStyledForm("Create Maintenance Work Order", 340))
			{
				ComboBox cboPlot = AddComboField(dlg, "Select Plot:", facade.GetAllPlotsLookup(), "display_text", "plot_id", 20);
				ComboBox cboType = AddComboField(dlg, "Work Type:", facade.GetWorkTypesLookup(), "work_type_name", "work_type_id", 75);
				ComboBox cboPrio = AddComboField(dlg, "Priority Level:", facade.GetPrioritiesLookup(), "priority_name", "priority_id", 130);
				TextBox txtDesc = AddTextField(dlg, "Work Description:", 185, "Lawn trimming and marker cleaning");

				Button btnSave = CreateSaveButton("Dispatch Work Order", 250);
				btnSave.Click += (s, e) =>
				{
					try
					{
						string reqCode = facade.CreateMaintenanceWorkOrder(Convert.ToInt32(cboPlot.SelectedValue), Convert.ToInt32(cboType.SelectedValue), Convert.ToInt32(cboPrio.SelectedValue), txtDesc.Text);
						MessageBox.Show($"Maintenance Request Created!\nWork Order ID: {reqCode}", "Dispatched", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK; dlg.Close();
					}
					catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
				};
				dlg.Controls.Add(btnSave);
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}

		private static Form CreateStyledForm(string title, int height)
		{
			return new Form { Text = "TAHANAN — " + title, Size = new Size(420, height), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.FromArgb(247, 245, 240), Font = new Font("Segoe UI", 9.5F) };
		}

		private static ComboBox AddComboField(Form f, string label, DataTable dt, string display, string val, int top)
		{
			f.Controls.Add(new Label { Text = label, Left = 25, Top = top, Width = 350, ForeColor = Color.FromArgb(17, 49, 39), Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
			ComboBox cb = new ComboBox { Left = 25, Top = top + 22, Width = 350, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = dt, DisplayMember = display, ValueMember = val };
			f.Controls.Add(cb);
			return cb;
		}

		private static TextBox AddTextField(Form f, string label, int top, string defaultVal = "")
		{
			f.Controls.Add(new Label { Text = label, Left = 25, Top = top, Width = 350, ForeColor = Color.FromArgb(17, 49, 39), Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
			TextBox tb = new TextBox { Left = 25, Top = top + 22, Width = 350, Text = defaultVal };
			f.Controls.Add(tb);
			return tb;
		}

		private static Button CreateSaveButton(string text, int top)
		{
			return new Button { Text = text, Left = 25, Top = top, Width = 350, Height = 36, BackColor = Color.FromArgb(17, 49, 39), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
		}
	}
}
