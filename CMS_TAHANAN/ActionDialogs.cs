using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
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
				Panel pnlCard = new Panel { Left = 545, Top = 110, Width = 380, Height = 330, BackColor = Color.FromArgb(239, 236, 228) };
				pnlCard.Controls.Add(new Label { Text = "Authorized Employee Portal", Left = 32, Top = 28, AutoSize = true, ForeColor = Color.FromArgb(40, 88, 63), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
				pnlCard.Controls.Add(new Label { Text = "Staff Sign In", Left = 30, Top = 48, AutoSize = true, ForeColor = Color.FromArgb(22, 36, 29), Font = new Font("Georgia", 18F, FontStyle.Bold) });
				pnlCard.Controls.Add(new Label { Text = "Enter your assigned Employee ID, work email, and\npasscode to sign in.", Left = 32, Top = 84, Width = 320, Height = 36, ForeColor = Color.FromArgb(95, 105, 98), Font = new Font("Segoe UI", 8.5F) });

				pnlCard.Controls.Add(new Label { Text = "EMPLOYEE ID", Left = 32, Top = 132, AutoSize = true, ForeColor = Color.FromArgb(75, 85, 78), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
				TextBox txtEmpNo = new TextBox { Left = 32, Top = 150, Width = 148, BackColor = Color.FromArgb(249, 248, 245) };
				pnlCard.Controls.Add(txtEmpNo);

				pnlCard.Controls.Add(new Label { Text = "EMPLOYEE PASSCODE", Left = 196, Top = 132, AutoSize = true, ForeColor = Color.FromArgb(75, 85, 78), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
				TextBox txtPass = new TextBox { Left = 196, Top = 150, Width = 152, UseSystemPasswordChar = true, BackColor = Color.FromArgb(249, 248, 245) };
				pnlCard.Controls.Add(txtPass);

				pnlCard.Controls.Add(new Label { Text = "WORK EMAIL", Left = 32, Top = 188, AutoSize = true, ForeColor = Color.FromArgb(75, 85, 78), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
				TextBox txtEmail = new TextBox { Left = 32, Top = 206, Width = 316, BackColor = Color.FromArgb(249, 248, 245) };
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

				pnlCard.Controls.Add(new Label { Text = "Davao · PHT (UTC+8)", Left = 248, Top = 296, AutoSize = true, ForeColor = Color.FromArgb(115, 125, 118), Font = new Font("Segoe UI", 7.5F) });

				dlg.Controls.Add(pnlCard);
				dlg.AcceptButton = btnLogin;
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}


		public static bool ShowNewReservationDialog(TahananSystemFacade facade)
		{
			DataTable availablePlots;
			bool previewOnly = false;
			string previewMessage = null;
			try
			{
				availablePlots = facade.GetAvailablePlots();
				if (availablePlots.Rows.Count == 0)
				{
					previewOnly = true;
					previewMessage = "No available plots found. Saving is disabled until available inventory exists.";
				}
			}
			catch (Exception ex)
			{
				previewOnly = true;
				previewMessage = "Database unavailable — preview only. " + ex.Message;
				availablePlots = new DataTable();
				availablePlots.Columns.Add("plot_id", typeof(int));
				availablePlots.Columns.Add("display_text", typeof(string));
				availablePlots.Columns.Add("official_price", typeof(decimal));
				availablePlots.Rows.Add(1, "PLT-2026-079 — Cremation Plot", 65000m);
			}

			using (Form dlg = new Form
			{
				Text = "New Plot Reservation",
				ClientSize = new Size(640, 712),
				MinimumSize = new Size(640, 650),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.None,
				BackColor = Color.FromArgb(250, 248, 244),
				Font = new Font("Segoe UI", 9.5F)
			})
			{
				Color forest = Color.FromArgb(23, 65, 47);
				Color ink = Color.FromArgb(55, 53, 49);
				TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
				layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
				layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
				layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
				dlg.Controls.Add(layout);

				Panel header = new Panel { Dock = DockStyle.Fill, BackColor = forest, Margin = Padding.Empty };
				header.Controls.Add(new Label { Text = "New Plot Reservation", Left = 31, Top = 24, AutoSize = true, ForeColor = Color.White, Font = new Font("Georgia", 16F, FontStyle.Bold) });
				header.Controls.Add(new Label { Text = "Issue a provisional plot booking with holding deposit", Left = 32, Top = 59, AutoSize = true, ForeColor = Color.FromArgb(126, 223, 180), Font = new Font("Segoe UI", 9.5F) });
				Button btnClose = new Button { Text = "×", Width = 38, Height = 38, Left = 578, Top = 28, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(220, 228, 223), BackColor = forest, Font = new Font("Segoe UI", 21F), Cursor = Cursors.Hand };
				btnClose.FlatAppearance.BorderSize = 0;
				btnClose.Click += (s, e) => dlg.Close();
				header.Controls.Add(btnClose);
				header.Resize += (s, e) => btnClose.Left = header.ClientSize.Width - btnClose.Width - 24;
				layout.Controls.Add(header, 0, 0);

				Panel body = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				layout.Controls.Add(body, 0, 1);
				TextBox txtName = AddReservationTextField(body, "APPLICANT FULL NAME *", 30, 20, 578, "e.g. Maria Rosario Santos", true);
				TextBox txtPhone = AddReservationTextField(body, "CONTACT PHONE *", 30, 112, 278, "+63 9XX XXX XXXX", true);
				TextBox txtEmail = AddReservationTextField(body, "EMAIL ADDRESS", 330, 112, 278, "name@email.com", true);
				ComboBox cboPlot = AddPlotComboField(body, "SELECT BURIAL PLOT", 30, 204, 278, availablePlots, "display_text", "plot_id");
				ComboBox cboHold = AddReservationComboField(body, "HOLDING PERIOD", 330, 204, 278, new[] { "7 Days Short Hold", "14 Days Standard Hold", "30 Days Extended Hold" });
				if (cboHold.Items.Count > 1) cboHold.SelectedIndex = 1;
				else if (cboHold.Items.Count > 0) cboHold.SelectedIndex = 0;
				TextBox txtDeposit = AddReservationTextField(body, "INITIAL DEPOSIT (PHP)", 30, 296, 278, "20000");
				TextBox txtTotal = AddReservationTextField(body, "TOTAL PLOT COST", 330, 296, 278, "₱65,000");
				txtTotal.ReadOnly = true;
				txtTotal.BackColor = Color.FromArgb(245, 245, 245);
				txtTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
				TextBox txtRemarks = AddReservationTextField(body, "APPLICANT REMARKS", 30, 388, 578, "e.g. Client requested lawn lot near the eastern perimeter walkway.", true);
				txtRemarks.Multiline = true;
				txtRemarks.Height = 72;
				txtRemarks.ScrollBars = ScrollBars.Vertical;
				Action updatePlotCost = () =>
				{
					if (cboPlot.SelectedItem is DataRowView selected && selected.Row.Table.Columns.Contains("official_price"))
						txtTotal.Text = "₱" + Convert.ToDecimal(selected["official_price"]).ToString("N0");
				};
				cboPlot.SelectedIndexChanged += (s, e) => updatePlotCost();
				updatePlotCost();

				Panel footer = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				footer.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(226, 222, 214) });
				Button btnCancel = new Button { Text = "Cancel", Width = 94, Height = 46, Left = 258, Top = 24, BackColor = Color.FromArgb(250, 248, 244), ForeColor = ink, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnCancel.FlatAppearance.BorderColor = Color.FromArgb(215, 211, 204);
				Button btnSave = new Button { Text = "✓  Confirm Reservation", Width = 242, Height = 46, Left = 368, Top = 24, BackColor = forest, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnSave.FlatAppearance.BorderSize = 0;
				footer.Resize += (s, e) =>
				{
					btnSave.Left = footer.ClientSize.Width - btnSave.Width - 30;
					btnCancel.Left = btnSave.Left - btnCancel.Width - 14;
					btnSave.Top = previewOnly ? 32 : 24;
					btnCancel.Top = btnSave.Top;
				};
				btnSave.Enabled = !previewOnly;
				if (previewOnly)
				{
					Label previewNotice = new Label { Text = previewMessage, Left = 30, Top = 5, Width = 570, Height = 22, ForeColor = Color.FromArgb(156, 83, 34), Font = new Font("Segoe UI", 8F), AutoEllipsis = true };
					footer.Controls.Add(previewNotice);
					btnSave.Top = 32;
					btnCancel.Top = 32;
				}
				btnSave.Click += (s, e) =>
				{
					if (string.IsNullOrWhiteSpace(txtName.Text) || txtName.Text == "e.g. Maria Rosario Santos" ||
						string.IsNullOrWhiteSpace(txtPhone.Text) || txtPhone.Text == "+63 9XX XXX XXXX")
					{
						MessageBox.Show("Enter the applicant's name and contact phone.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					string email = txtEmail.Text == "name@email.com" ? "" : txtEmail.Text.Trim();
					if (email.Length > 0 && (!email.Contains("@") || !email.Contains(".")))
					{
						MessageBox.Show("Enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					if (!decimal.TryParse(txtDeposit.Text, out decimal deposit) || deposit < 0)
					{
						MessageBox.Show("Enter a valid non-negative initial deposit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					int[] holdingDays = { 7, 14, 30 };
					try
					{
						string remarks = txtRemarks.Text == "e.g. Client requested lawn lot near the eastern perimeter walkway." ? "" : txtRemarks.Text.Trim();
						string receiptNo = facade.ReservePlotWithDeposit(Convert.ToInt32(cboPlot.SelectedValue), txtName.Text.Trim(), txtPhone.Text.Trim(), email, remarks, holdingDays[cboHold.SelectedIndex], deposit, 1);
						MessageBox.Show($"Reservation Confirmed!\nOfficial Receipt: {receiptNo}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK;
						dlg.Close();
					}
					catch (Exception ex)
					{
						MessageBox.Show("Could not save reservation: " + ex.Message, "Reservation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				};
				footer.Controls.Add(btnCancel);
				footer.Controls.Add(btnSave);
				layout.Controls.Add(footer, 0, 2);
				dlg.CancelButton = btnCancel;
				dlg.AcceptButton = btnSave;
				dlg.Shown += (s, e) =>
				{
					if (dlg.WindowState == FormWindowState.Minimized) dlg.WindowState = FormWindowState.Normal;
				};
				Form owner = Form.ActiveForm;
				return (owner == null ? dlg.ShowDialog() : dlg.ShowDialog(owner)) == DialogResult.OK;
			}
		}

		private static TextBox AddReservationTextField(Control parent, string labelText, int left, int top, int width, string initialValue, bool placeholder = false)
		{
			Label label = new Label { Text = labelText, Left = left, Top = top, AutoSize = true, ForeColor = Color.FromArgb(97, 94, 88), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
			TextBox input = new TextBox { Left = left, Top = top + 21, Width = width, Height = 47, AutoSize = false, Text = initialValue, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, ForeColor = placeholder ? Color.FromArgb(145, 145, 145) : Color.FromArgb(55, 53, 49), Font = new Font("Segoe UI", 10F) };
			if (placeholder)
			{
				input.Tag = initialValue;
				input.Enter += (s, e) => { if (input.Text == (string)input.Tag) { input.Clear(); input.ForeColor = Color.FromArgb(55, 53, 49); } };
				input.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(input.Text)) { input.Text = (string)input.Tag; input.ForeColor = Color.FromArgb(145, 145, 145); } };
			}
			parent.Controls.Add(label);
			parent.Controls.Add(input);
			return input;
		}

		private static ComboBox AddReservationComboField(Control parent, string labelText, int left, int top, int width, string[] options)
		{
			Label label = new Label { Text = labelText, Left = left, Top = top, AutoSize = true, ForeColor = Color.FromArgb(97, 94, 88), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
			ComboBox input = new ComboBox { Left = left, Top = top + 21, Width = width, Height = 47, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White, ForeColor = Color.FromArgb(55, 53, 49), Font = new Font("Segoe UI", 10F) };
			input.Items.AddRange(options);
			parent.Controls.Add(label);
			parent.Controls.Add(input);
			return input;
		}

		public static bool ShowRecordPaymentDialog(TahananSystemFacade facade)
		{
			DataTable plots;
			DataTable paymentMethods;
			bool previewOnly = false;
			string previewMessage = null;
			try
			{
				plots = facade.GetAllPlotsLookup();
				paymentMethods = facade.GetPaymentMethodsLookup();
				if (plots.Rows.Count == 0 || paymentMethods.Rows.Count == 0)
				{
					previewOnly = true;
					previewMessage = "No plots or payment methods are available. Preview only; recording is disabled.";
				}
			}
			catch (Exception ex)
			{
				previewOnly = true;
				previewMessage = "Database unavailable — preview only. Recording is disabled. " + ex.Message;
				plots = CreateMaintenanceLookup("plot_id", "display_text", 1, "PLT-2026-084");
				paymentMethods = CreateMaintenanceLookup("payment_method_id", "method_name", 1, "Cash");
			}
			if (plots.Rows.Count == 0) plots = CreateMaintenanceLookup("plot_id", "display_text", 1, "PLT-2026-084");
			if (paymentMethods.Rows.Count == 0) paymentMethods = CreateMaintenanceLookup("payment_method_id", "method_name", 1, "Cash");

			using (Form dlg = new Form
			{
				Text = "Record Payment & Issue Receipt",
				ClientSize = new Size(640, 625),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.None,
				BackColor = Color.FromArgb(250, 248, 244),
				Font = new Font("Segoe UI", 9.5F)
			})
			{
				Color forest = Color.FromArgb(23, 65, 47);
				Color ink = Color.FromArgb(55, 53, 49);
				TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
				layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
				layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
				layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
				dlg.Controls.Add(layout);

				Panel header = new Panel { Dock = DockStyle.Fill, BackColor = forest, Margin = Padding.Empty };
				header.Controls.Add(new Label { Text = "Record Payment & Issue Receipt", Left = 31, Top = 24, AutoSize = true, ForeColor = Color.White, Font = new Font("Georgia", 16F, FontStyle.Bold) });
				header.Controls.Add(new Label { Text = "Capture payment details and generate an official receipt", Left = 32, Top = 59, AutoSize = true, ForeColor = Color.FromArgb(126, 223, 180), Font = new Font("Segoe UI", 9.5F) });
				Button btnClose = new Button { Text = "×", Width = 38, Height = 38, Top = 28, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(220, 228, 223), BackColor = forest, Font = new Font("Segoe UI", 21F), Cursor = Cursors.Hand };
				btnClose.FlatAppearance.BorderSize = 0;
				btnClose.Click += (s, e) => dlg.Close();
				header.Controls.Add(btnClose);
				header.Resize += (s, e) => btnClose.Left = header.ClientSize.Width - btnClose.Width - 24;
				layout.Controls.Add(header, 0, 0);

				Panel body = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				layout.Controls.Add(body, 0, 1);
				TextBox txtPayer = AddReservationTextField(body, "PAYER / CLIENT NAME *", 31, 24, 279, "Enter full name", true);
				ComboBox cboPlot = AddPlotComboField(body, "TARGET PLOT ID *", 331, 24, 279, plots, "display_text", "plot_id");
				TextBox txtAmount = AddReservationTextField(body, "AMOUNT PAID (₱) *", 31, 116, 279, "0.00", true);
				ComboBox cboMethod = AddPlotComboField(body, "PAYMENT CHANNEL *", 331, 116, 279, paymentMethods, "method_name", "payment_method_id");
				TextBox txtPurpose = AddReservationTextField(body, "PAYMENT PURPOSE / PARTICULARS *", 31, 208, 579, "Plot purchase, reservation deposit, or other particulars", true);
				Panel birBanner = new Panel { Left = 31, Top = 286, Width = 579, Height = 78, BackColor = Color.FromArgb(237, 243, 235) };
				birBanner.Controls.Add(new Label { Text = "OFFICIAL RECEIPT", Left = 16, Top = 12, AutoSize = true, ForeColor = forest, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
				birBanner.Controls.Add(new Label { Text = "An official receipt number will be generated after the payment is successfully recorded.", Left = 16, Top = 36, Width = 545, Height = 30, ForeColor = Color.FromArgb(77, 89, 80), Font = new Font("Segoe UI", 8.5F) });
				body.Controls.Add(birBanner);

				Panel footer = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				footer.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(226, 222, 214) });
				Button btnCancel = new Button { Text = "Cancel", Width = 94, Height = 46, Top = 24, BackColor = Color.FromArgb(250, 248, 244), ForeColor = ink, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnCancel.FlatAppearance.BorderColor = Color.FromArgb(215, 211, 204);
				Button btnSave = new Button { Text = "Record & Issue Receipt", Width = 250, Height = 46, Top = 24, BackColor = forest, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand, Enabled = !previewOnly };
				btnSave.FlatAppearance.BorderSize = 0;
				if (previewOnly)
				{
					footer.Controls.Add(new Label { Text = previewMessage, Left = 30, Top = 5, Width = 570, Height = 18, ForeColor = Color.FromArgb(156, 83, 34), Font = new Font("Segoe UI", 8F), AutoEllipsis = true });
					btnSave.Top = 32;
					btnCancel.Top = 32;
				}
				footer.Resize += (s, e) =>
				{
					btnSave.Left = footer.ClientSize.Width - btnSave.Width - 30;
					btnCancel.Left = btnSave.Left - btnCancel.Width - 14;
				};
				btnCancel.Click += (s, e) => dlg.Close();
				btnSave.Click += (s, e) =>
				{
					decimal amount;
					if (string.IsNullOrWhiteSpace(txtPayer.Text) || txtPayer.Text == "Enter full name")
					{
						MessageBox.Show("Enter the payer or client name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					if (string.IsNullOrWhiteSpace(txtPurpose.Text) || txtPurpose.Text == "Plot purchase, reservation deposit, or other particulars")
					{
						MessageBox.Show("Enter the payment purpose or particulars.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
					{
						MessageBox.Show("Enter a valid payment amount greater than zero.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					try
					{
						string receiptNo = facade.ProcessPayment(Convert.ToInt32(cboPlot.SelectedValue), txtPayer.Text.Trim(), Convert.ToByte(cboMethod.SelectedValue), txtPurpose.Text.Trim(), amount);
						MessageBox.Show("Payment recorded successfully.\nOfficial Receipt: " + receiptNo, "Receipt Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK;
						dlg.Close();
					}
					catch (Exception ex)
					{
						MessageBox.Show("Could not record payment or issue the receipt: " + ex.Message, "Payment Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				};
				footer.Controls.Add(btnCancel);
				footer.Controls.Add(btnSave);
				layout.Controls.Add(footer, 0, 2);
				dlg.CancelButton = btnCancel;
				dlg.AcceptButton = btnSave;
				Form owner = Form.ActiveForm;
				return (owner == null ? dlg.ShowDialog() : dlg.ShowDialog(owner)) == DialogResult.OK;
			}
		}

		public static void ShowBurialPlotDetailsDialog(string plotCode, string section, string classification, string status, string occupant, string ownerFamily, string plotInfo, string notes)
		{
			string valuation = !string.IsNullOrWhiteSpace(plotInfo) ? plotInfo : "Not recorded";
			string registeredDate = "Not recorded";
			string owner = string.IsNullOrWhiteSpace(occupant) || occupant.Trim() == "—" ? "Not assigned" : occupant.Trim();
			string deedHolder = string.IsNullOrWhiteSpace(ownerFamily) || ownerFamily.Trim() == "—" ? "Not recorded" : ownerFamily.Trim();
			string visibleNotes = string.Join(Environment.NewLine, (notes ?? string.Empty).Replace(((char)13).ToString(), string.Empty).Split(new[] { (char)10 }, StringSplitOptions.RemoveEmptyEntries)
				.Where(line => !line.StartsWith("Occupant / Applicant Name:", StringComparison.OrdinalIgnoreCase) &&
					!line.StartsWith("Owner / Family Deed:", StringComparison.OrdinalIgnoreCase))).Trim();
			if (string.IsNullOrWhiteSpace(visibleNotes)) visibleNotes = "No additional notes recorded.";
			string sectionText = string.IsNullOrWhiteSpace(section) ? "Not recorded" : section.Trim();
			string statusText = string.IsNullOrWhiteSpace(status) ? "Not recorded" : status.Trim();

			using (Form dlg = new Form
			{
				Text = "Burial Plot Details",
				ClientSize = new Size(540, 570),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.FixedDialog,
				MaximizeBox = false,
				MinimizeBox = false,
				BackColor = Color.FromArgb(250, 248, 244),
				Font = new Font("Segoe UI", 9F)
			})
			{
				Color forest = Color.FromArgb(23, 65, 47);
				Color ink = Color.FromArgb(55, 53, 49);
				Panel header = new Panel { Location = new Point(0, 0), Size = new Size(540, 78), BackColor = forest };
				header.Controls.Add(new Label { Text = "◉", Left = 22, Top = 18, Width = 42, Height = 42, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(126, 223, 180), BackColor = Color.FromArgb(40, 88, 63), Font = new Font("Segoe UI Symbol", 18F) });
				header.Controls.Add(new Label { Text = plotCode, Left = 72, Top = 17, Width = 390, Height = 25, ForeColor = Color.White, Font = new Font("Georgia", 13F, FontStyle.Bold), AutoEllipsis = true });
				header.Controls.Add(new Label { Text = sectionText, Left = 73, Top = 43, Width = 390, Height = 20, ForeColor = Color.FromArgb(161, 220, 191), Font = new Font("Segoe UI", 8.5F), AutoEllipsis = true });
				Button close = new Button { Text = "×", Width = 34, Height = 34, Anchor = AnchorStyles.Top | AnchorStyles.Right, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(220, 228, 223), BackColor = forest, Font = new Font("Segoe UI", 20F), Cursor = Cursors.Hand };
				close.FlatAppearance.BorderSize = 0;
				close.Left = dlg.ClientSize.Width - close.Width - 14;
				close.Top = 20;
				close.Click += (s, e) => dlg.Close();
				header.Controls.Add(close);
				header.Resize += (s, e) => close.Left = header.ClientSize.Width - close.Width - 14;
				dlg.Controls.Add(header);

				Panel body = new Panel { Location = new Point(0, 78), Size = new Size(540, 492), BackColor = Color.FromArgb(250, 248, 244) };
				dlg.Controls.Add(body);
				body.Controls.Add(new Label { Text = "CLASSIFICATION", Left = 24, Top = 20, Width = 220, Height = 18, ForeColor = Color.FromArgb(135, 130, 120), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
				body.Controls.Add(new Label { Text = string.IsNullOrWhiteSpace(classification) ? "Not recorded" : classification, Left = 24, Top = 39, Width = 250, Height = 26, ForeColor = ink, Font = new Font("Georgia", 13F, FontStyle.Bold), AutoEllipsis = true });
				body.Controls.Add(new Label { Text = "CURRENT STATUS", Left = 335, Top = 20, Width = 175, Height = 18, ForeColor = Color.FromArgb(135, 130, 120), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight });
				Label statusValue = new Label { Text = "●  " + statusText, Left = 335, Top = 39, Width = 175, Height = 25, ForeColor = Color.FromArgb(55, 53, 49), BackColor = Color.FromArgb(235, 232, 225), Font = new Font("Segoe UI", 8F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, AutoEllipsis = true };
				body.Controls.Add(statusValue);
				body.Controls.Add(new Panel { Left = 24, Top = 76, Width = 486, Height = 1, BackColor = Color.FromArgb(230, 226, 218) });

				AddBurialPlotInfoCard(body, "OCCUPANT NAME", owner, 24, 96);
				AddBurialPlotInfoCard(body, "DEED HOLDER / FAMILY", deedHolder, 270, 96);
				AddBurialPlotInfoCard(body, "INTERMENT / REGISTRATION", registeredDate, 24, 174);
				AddBurialPlotInfoCard(body, "OFFICIAL VALUATION", valuation, 270, 174);

				Panel details = new Panel { Left = 24, Top = 260, Width = 486, Height = 174, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
				details.Controls.Add(new Label { Text = "Dimensions:", Left = 14, Top = 12, Width = 165, Height = 20, ForeColor = Color.FromArgb(105, 101, 94) });
				details.Controls.Add(new Label { Text = "Not recorded", Left = 180, Top = 12, Width = 288, Height = 20, ForeColor = ink, TextAlign = ContentAlignment.MiddleRight });
				details.Controls.Add(new Label { Text = "Cemetery Grid Position:", Left = 14, Top = 38, Width = 165, Height = 20, ForeColor = Color.FromArgb(105, 101, 94) });
				details.Controls.Add(new Label { Text = sectionText, Left = 180, Top = 38, Width = 288, Height = 20, ForeColor = ink, TextAlign = ContentAlignment.MiddleRight, AutoEllipsis = true });
				details.Controls.Add(new Label { Text = "Certificate of Perpetual Care:", Left = 14, Top = 64, Width = 195, Height = 20, ForeColor = Color.FromArgb(105, 101, 94) });
				details.Controls.Add(new Label { Text = "Not recorded", Left = 210, Top = 64, Width = 258, Height = 20, ForeColor = Color.FromArgb(40, 125, 94), Font = new Font("Segoe UI", 8F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight });
				details.Controls.Add(new Panel { Left = 12, Top = 92, Width = 460, Height = 1, BackColor = Color.FromArgb(238, 235, 229) });
				details.Controls.Add(new Label { Text = "Notes:", Left = 14, Top = 100, Width = 440, Height = 18, ForeColor = Color.FromArgb(135, 130, 120), Font = new Font("Segoe UI", 8F, FontStyle.Bold) });
				details.Controls.Add(new Label { Text = visibleNotes, Left = 14, Top = 120, Width = 440, Height = 34, ForeColor = Color.FromArgb(105, 101, 94), Font = new Font("Segoe UI", 8F, FontStyle.Italic), AutoEllipsis = true });
				body.Controls.Add(details);

				Button btnClose = new Button { Text = "Close", Width = 92, Height = 38, Left = 418, Top = 454, BackColor = Color.FromArgb(235, 232, 225), ForeColor = ink, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnClose.FlatAppearance.BorderSize = 0;
				btnClose.Click += (s, e) => dlg.Close();
				body.Controls.Add(btnClose);
				Form ownerForm = Form.ActiveForm;
				if (ownerForm == null) dlg.ShowDialog(); else dlg.ShowDialog(ownerForm);
			}
		}

		private static void AddBurialPlotInfoCard(Control parent, string title, string value, int left, int top)
		{
			Panel card = new Panel { Left = left, Top = top, Width = 240, Height = 66, BackColor = Color.FromArgb(239, 236, 228) };
			card.Controls.Add(new Label { Text = title, Left = 12, Top = 10, Width = 216, Height = 17, ForeColor = Color.FromArgb(135, 130, 120), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), AutoEllipsis = true });
			card.Controls.Add(new Label { Text = string.IsNullOrWhiteSpace(value) ? "Not recorded" : value, Left = 12, Top = 31, Width = 216, Height = 23, ForeColor = Color.FromArgb(55, 53, 49), Font = new Font("Segoe UI", 9F, FontStyle.Bold), AutoEllipsis = true });
			parent.Controls.Add(card);
		}

		public static bool ShowAddPlotDialog(TahananSystemFacade facade)
		{
			DataTable sections;
			DataTable plotTypes;
			DataTable statuses;
			bool previewOnly = false;
			string lookupError = null;
			try
			{
				sections = facade.GetSectionsLookup();
				plotTypes = facade.GetClassificationsLookup();
				statuses = facade.GetPlotStatusesLookup();
			}
			catch (SqlException ex)
			{
				previewOnly = true;
				lookupError = ex.Message;
				sections = CreatePlotPreviewLookup("section_id", typeof(int), "section_name", typeof(string), 1, "Section A - St. Gabriel (Lawn Lots)");
				sections.Rows.Add(2, "Section B - St. Michael (Family Estates)");
				sections.Rows.Add(3, "Section C - St. Raphael (Columbarium)");
				sections.Rows.Add(4, "Section D - Holy Cross (Garden Circle)");
				plotTypes = CreatePlotPreviewLookup("classification_id", typeof(int), "classification_name", typeof(string), 1, "Standard Plot");
				plotTypes.Rows.Add(2, "Family Plot");
				plotTypes.Rows.Add(3, "Premium Garden");
				plotTypes.Rows.Add(4, "Cremation Plot");
				statuses = CreatePlotPreviewLookup("status_name", typeof(string), null, null, "Available", null);
				statuses.Rows.Add("Occupied");
				statuses.Rows.Add("Reserved");
			}

			using (Form dlg = new Form
			{
				Text = "Add New Burial Plot",
				ClientSize = new Size(716, 628),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.FixedDialog,
				MaximizeBox = false,
				MinimizeBox = false,
				BackColor = Color.FromArgb(250, 248, 244),
				Font = new Font("Segoe UI", 9.5F)
			})
			{
				Color forest = Color.FromArgb(23, 65, 47);
				Color ink = Color.FromArgb(55, 53, 49);
				Panel header = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = forest };
				header.Controls.Add(new Label { Text = "Add New Burial Plot", Left = 31, Top = 24, AutoSize = true, ForeColor = Color.White, Font = new Font("Georgia", 16F, FontStyle.Bold) });
				header.Controls.Add(new Label { Text = "Register a new cemetery lot record to inventory", Left = 32, Top = 59, AutoSize = true, ForeColor = Color.FromArgb(126, 223, 180), Font = new Font("Segoe UI", 9.5F) });
				Button btnClose = new Button { Text = "×", Width = 38, Height = 38, Left = 660, Top = 28, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(220, 228, 223), BackColor = forest, Font = new Font("Segoe UI", 21F, FontStyle.Regular), Cursor = Cursors.Hand };
				btnClose.FlatAppearance.BorderSize = 0;
				btnClose.Click += (s, e) => dlg.Close();
				header.Controls.Add(btnClose);
				dlg.Controls.Add(header);

				TextBox txtCode = AddPlotTextField(dlg, "PLOT IDENTIFIER *", 32, 132, 319, "PLT-2026-323");
				ComboBox cboSection = AddPlotComboField(dlg, "SANCTUARY SECTION", 371, 132, 319, sections, "section_name", "section_id");
				ComboBox cboType = AddPlotComboField(dlg, "PLOT TYPE", 32, 224, 206, plotTypes, "classification_name", "classification_id");
				ComboBox cboStatus = AddPlotComboField(dlg, "STATUS", 258, 224, 206, statuses, "status_name", "status_name");
				TextBox txtPrice = AddPlotTextField(dlg, "PRICE (PHP)", 484, 224, 206, "65000");
				TextBox txtBlock = AddPlotTextField(dlg, "BLOCK / SECTOR", 32, 315, 319, "Block 7");
				TextBox txtRow = AddPlotTextField(dlg, "ROW / LOT NUMBER", 371, 315, 319, "Row A-01");
				TextBox txtApplicant = AddPlotTextField(dlg, "OCCUPANT / APPLICANT NAME", 32, 406, 319, "", out Label lblApplicant);
				TextBox txtOwner = AddPlotTextField(dlg, "OWNER / FAMILY DEED", 371, 406, 319, "", out Label lblOwner);
				lblApplicant.Visible = false;
				txtApplicant.Visible = false;
				lblOwner.Visible = false;
				txtOwner.Visible = false;
				TextBox txtNotes = AddPlotTextField(dlg, "FIELD NOTES & MARKER SPECIFICATIONS", 32, 406, 658, "", out Label lblNotes);
				txtNotes.Multiline = true;
				txtNotes.Height = 72;
				txtNotes.ScrollBars = ScrollBars.Vertical;
				txtNotes.ForeColor = Color.FromArgb(145, 145, 145);
				txtNotes.Text = "e.g. Flat granite marker entitlement, perpetual maintenance included.";
				txtNotes.Tag = txtNotes.Text;
				txtNotes.Enter += (s, e) =>
				{
					if (txtNotes.Text == (string)txtNotes.Tag)
					{
						txtNotes.Clear();
						txtNotes.ForeColor = ink;
					}
				};
				txtNotes.Leave += (s, e) =>
				{
					if (string.IsNullOrWhiteSpace(txtNotes.Text))
					{
						txtNotes.Text = (string)txtNotes.Tag;
						txtNotes.ForeColor = Color.FromArgb(145, 145, 145);
					}
				};

				Label previewNotice = null;
				if (previewOnly)
				{
					previewNotice = new Label
					{
						Text = "Database unavailable — preview only. Saving is disabled until the database connects.",
						Left = 32,
						Top = 502,
						Width = 658,
						Height = 20,
						ForeColor = Color.FromArgb(156, 83, 34),
						Font = new Font("Segoe UI", 8F)
					};
					previewNotice.Tag = lookupError;
					dlg.Controls.Add(previewNotice);
				}

				Panel divider = new Panel { Left = 32, Top = 526, Width = 658, Height = 1, BackColor = Color.FromArgb(226, 222, 214) };
				dlg.Controls.Add(divider);
				Button btnCancel = new Button { Text = "Cancel", Left = 367, Top = 548, Width = 94, Height = 52, BackColor = Color.FromArgb(250, 248, 244), ForeColor = ink, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnCancel.FlatAppearance.BorderColor = Color.FromArgb(215, 211, 204);
				btnCancel.Click += (s, e) => dlg.Close();
				Button btnSave = new Button { Text = "✓  Save Plot Record", Left = 476, Top = 548, Width = 214, Height = 52, BackColor = forest, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnSave.FlatAppearance.BorderSize = 0;
				btnSave.Enabled = !previewOnly;

				Action updateConditionalFields = () =>
				{
					bool showOccupantFields = string.Equals(cboStatus.Text.Trim(), "Reserved", StringComparison.OrdinalIgnoreCase) ||
						string.Equals(cboStatus.Text.Trim(), "Occupied", StringComparison.OrdinalIgnoreCase);
					lblApplicant.Visible = showOccupantFields;
					txtApplicant.Visible = showOccupantFields;
					lblOwner.Visible = showOccupantFields;
					txtOwner.Visible = showOccupantFields;

					int notesTop = showOccupantFields ? 482 : 406;
					int previewTop = showOccupantFields ? 584 : 502;
					int dividerTop = showOccupantFields ? 610 : 526;
					int footerTop = showOccupantFields ? 632 : 548;
					dlg.ClientSize = new Size(716, showOccupantFields ? 704 : 628);
					lblNotes.Top = notesTop;
					txtNotes.Top = notesTop + 21;
					if (previewNotice != null) previewNotice.Top = previewTop;
					divider.Top = dividerTop;
					btnCancel.Top = footerTop;
					btnSave.Top = footerTop;
				};
				cboStatus.SelectedIndexChanged += (s, e) => updateConditionalFields();
				updateConditionalFields();
				btnSave.Click += (s, e) =>
				{
					if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtBlock.Text) || string.IsNullOrWhiteSpace(txtRow.Text))
					{
						MessageBox.Show("Enter a plot identifier, block, and row/lot number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					if (cboSection.SelectedValue == null || cboSection.SelectedValue == DBNull.Value)
					{
						MessageBox.Show("This sanctuary section is not configured in the database. Select a configured section or ask an administrator to add it.", "Section Not Configured", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					bool requiresOccupantDetails = string.Equals(cboStatus.Text.Trim(), "Reserved", StringComparison.OrdinalIgnoreCase) ||
						string.Equals(cboStatus.Text.Trim(), "Occupied", StringComparison.OrdinalIgnoreCase);
					if (requiresOccupantDetails && (string.IsNullOrWhiteSpace(txtApplicant.Text) || string.IsNullOrWhiteSpace(txtOwner.Text)))
					{
						MessageBox.Show("Enter the occupant/applicant name and owner/family deed for reserved or occupied plots.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
					{
						MessageBox.Show("Enter a valid non-negative plot price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					try
					{
						string notes = txtNotes.Text == (string)txtNotes.Tag ? "" : txtNotes.Text.Trim();
						if (requiresOccupantDetails)
						{
							string assignment = "Occupant / Applicant Name: " + txtApplicant.Text.Trim() + Environment.NewLine +
								"Owner / Family Deed: " + txtOwner.Text.Trim();
							notes = string.IsNullOrWhiteSpace(notes) ? assignment : notes + Environment.NewLine + Environment.NewLine + assignment;
						}
						facade.AddNewBurialPlot(txtCode.Text.Trim(), Convert.ToInt32(cboSection.SelectedValue), Convert.ToInt32(cboType.SelectedValue), cboStatus.SelectedValue.ToString(), txtBlock.Text.Trim(), txtRow.Text.Trim(), notes, price);
						MessageBox.Show($"Plot {txtCode.Text.Trim().ToUpper()} added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK;
						dlg.Close();
					}
					catch (Exception ex)
					{
						MessageBox.Show("Could not save plot: " + ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				};
				dlg.Controls.Add(btnCancel);
				dlg.Controls.Add(btnSave);
				dlg.CancelButton = btnCancel;
				dlg.AcceptButton = btnSave;
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}

		private static DataTable CreatePlotPreviewLookup(string firstColumn, Type firstType, string secondColumn, Type secondType, object firstValue, object secondValue)
		{
			DataTable lookup = new DataTable();
			lookup.Columns.Add(firstColumn, firstType);
			if (secondColumn != null) lookup.Columns.Add(secondColumn, secondType);
			if (secondColumn == null) lookup.Rows.Add(firstValue);
			else lookup.Rows.Add(firstValue, secondValue);
			return lookup;
		}

		private static TextBox AddPlotTextField(Form form, string labelText, int left, int top, int width, string initialValue)
		{
			return AddPlotTextField(form, labelText, left, top, width, initialValue, out Label unusedLabel);
		}

		private static TextBox AddPlotTextField(Form form, string labelText, int left, int top, int width, string initialValue, out Label label)
		{
			label = new Label { Text = labelText, Left = left, Top = top, AutoSize = true, ForeColor = Color.FromArgb(97, 94, 88), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
			TextBox input = new TextBox { Left = left, Top = top + 21, Width = width, Height = 47, AutoSize = false, Text = initialValue, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, ForeColor = Color.FromArgb(55, 53, 49), Font = new Font("Segoe UI", 10F) };
			form.Controls.Add(label);
			form.Controls.Add(input);
			return input;
		}

		private static ComboBox AddPlotComboField(Control form, string labelText, int left, int top, int width, DataTable data, string display, string value)
		{
			Label label = new Label { Text = labelText, Left = left, Top = top, AutoSize = true, ForeColor = Color.FromArgb(97, 94, 88), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
			ComboBox input = new ComboBox { Left = left, Top = top + 21, Width = width, Height = 47, IntegralHeight = false, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = data, DisplayMember = display, ValueMember = value, BackColor = Color.White, ForeColor = Color.FromArgb(55, 53, 49), Font = new Font("Segoe UI", 10F) };
			form.Controls.Add(label);
			form.Controls.Add(input);
			return input;
		}

		public static bool ShowAddClassificationDialog(TahananSystemFacade facade)
		{
			using (Form dlg = new Form
			{
				Text = "Add Grave Classification",
				ClientSize = new Size(720, 820),
				MinimumSize = new Size(680, 680),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.None,
				MaximizeBox = false,
				MinimizeBox = false,
				BackColor = Color.FromArgb(250, 248, 244),
				Font = new Font("Segoe UI", 9.5F)
			})
			{
				Color forest = Color.FromArgb(23, 65, 47);
				Color ink = Color.FromArgb(55, 53, 49);
				TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
				layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
				layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
				layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
				dlg.Controls.Add(layout);
				Panel header = new Panel { Dock = DockStyle.Fill, BackColor = forest, Margin = Padding.Empty };
				header.Controls.Add(new Label { Text = "Add Grave Classification", Left = 31, Top = 24, AutoSize = true, ForeColor = Color.White, Font = new Font("Georgia", 16F, FontStyle.Bold) });
				header.Controls.Add(new Label { Text = "Define plot specifications, standard dimensions, pricing & legal land deed terms", Left = 32, Top = 59, AutoSize = true, ForeColor = Color.FromArgb(126, 223, 180), Font = new Font("Segoe UI", 9.5F) });
				Button btnClose = new Button { Text = "×", Width = 38, Height = 38, Anchor = AnchorStyles.Top | AnchorStyles.Right, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(220, 228, 223), BackColor = forest, Font = new Font("Segoe UI", 21F), Cursor = Cursors.Hand };
				btnClose.Left = 664;
				btnClose.Top = 28;
				btnClose.FlatAppearance.BorderSize = 0;
				btnClose.Click += (s, e) => dlg.Close();
				header.Controls.Add(btnClose);
				header.Resize += (s, e) => btnClose.Left = header.ClientSize.Width - btnClose.Width - 24;
				layout.Controls.Add(header, 0, 0);

				Panel footer = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				Panel divider = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(226, 222, 214) };
				footer.Controls.Add(divider);
				Button btnCancel = new Button { Text = "Cancel", Width = 94, Height = 46, Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = Color.FromArgb(250, 248, 244), ForeColor = ink, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnCancel.FlatAppearance.BorderColor = Color.FromArgb(215, 211, 204);
				Button btnSave = new Button { Text = "✓  Save Classification & Legal Terms", Width = 342, Height = 46, Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = forest, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnSave.FlatAppearance.BorderSize = 0;
				footer.Resize += (s, e) =>
				{
					btnSave.Left = footer.ClientSize.Width - btnSave.Width - 20;
					btnSave.Top = 24;
					btnCancel.Left = btnSave.Left - btnCancel.Width - 14;
					btnCancel.Top = 24;
				};
				footer.Controls.Add(btnCancel);
				footer.Controls.Add(btnSave);
				layout.Controls.Add(footer, 0, 2);

				Panel body = new Panel { Dock = DockStyle.Fill, AutoScroll = true, AutoScrollMinSize = new Size(0, 730), BackColor = Color.FromArgb(250, 248, 244), Padding = new Padding(30, 18, 30, 18), Margin = Padding.Empty };
				layout.Controls.Add(body, 0, 1);

				TextBox txtName = AddClassificationTextField(body, "CLASSIFICATION NAME *", 0, 12, 640, "e.g. Executive Memorial Arbor", true);
				TextBox txtDimensions = AddClassificationTextField(body, "STANDARD DIMENSIONS", 0, 104, 310, "1.5m x 2.5m");
				TextBox txtCapacity = AddClassificationTextField(body, "INTERMENT CAPACITY", 330, 104, 310, "2 underground vaults");
				TextBox txtPrice = AddClassificationTextField(body, "OFFICIAL PRICE (PHP ₱)", 0, 196, 310, "85000");
				ComboBox cboStatus = AddClassificationComboField(body, "INVENTORY STATUS", 330, 196, 310, new[] { "Active (Available for Sale)", "Inactive" });
				TextBox txtDescription = AddClassificationTextField(body, "DESCRIPTION & ENTITLEMENTS", 0, 288, 640, "Describe lot features, landscape hedge, monument specifications...", true);
				txtDescription.Multiline = true;
				txtDescription.Height = 72;
				txtDescription.ScrollBars = ScrollBars.Vertical;
				Label legalHeading = new Label { Text = "▤  LAND TENURE & LEGAL PAPERWORK SPECIFICATIONS", Left = 30, Top = 380, Width = 640, Height = 38, ForeColor = Color.FromArgb(35, 38, 34), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), BorderStyle = BorderStyle.None };
				Panel legalDivider = new Panel { Left = 30, Top = 370, Width = 640, Height = 1, BackColor = Color.FromArgb(215, 211, 204) };
				body.Controls.Add(legalDivider);
				body.Controls.Add(legalHeading);
				TextBox txtDeed = AddClassificationTextField(body, "LEGAL DEED / TITLE INSTRUMENT", 0, 430, 310, "Deed of Perpetual Sepulture & Memorial Rights");
				TextBox txtCadastre = AddClassificationTextField(body, "CADASTRAL LAND CLASSIFICATION", 330, 430, 310, "Subdivided Memorial Ground Plot (Perpetual Usufruct)");
				TextBox txtLaws = AddClassificationTextField(body, "GOVERNING REGULATORY LAWS", 0, 512, 310, "Presidential Decree No. 856 & HLURB Res. 941");
				TextBox txtTrust = AddClassificationTextField(body, "PERPETUAL CARE TRUST GUARANTEE", 330, 512, 310, "Included in perpetuity (Accredited fiduciary trust)");
				TextBox txtTransfer = AddClassificationTextField(body, "TRANSFERABILITY & INHERITANCE", 0, 594, 310, "Transferable to direct heirs via notarized Deed of Assignment");
				TextBox txtRights = AddClassificationTextField(body, "INTERMENT & MONUMENT RIGHTS", 330, 594, 310, "Exclusive perpetual sepulture & burial monument rights");

				btnSave.Click += (s, e) =>
				{
					if (string.IsNullOrWhiteSpace(txtName.Text) || txtName.Text == "e.g. Executive Memorial Arbor")
					{
						MessageBox.Show("Enter a classification name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
					{
						MessageBox.Show("Enter a valid non-negative official price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					try
					{
						string description = txtDescription.Text == (string)txtDescription.Tag ? "" : txtDescription.Text.Trim();
						facade.AddGraveClassification(txtName.Text.Trim(), txtDimensions.Text.Trim(), txtCapacity.Text.Trim(), price,
							cboStatus.SelectedIndex == 0, description, txtDeed.Text.Trim(), txtCadastre.Text.Trim(),
							txtLaws.Text.Trim(), txtTrust.Text.Trim(), txtTransfer.Text.Trim(), txtRights.Text.Trim());
						MessageBox.Show("Grave classification added successfully.", "Classification Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK;
						dlg.Close();
					}
					catch (Exception ex)
					{
						MessageBox.Show("Could not save classification: " + ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				};
				dlg.CancelButton = btnCancel;
				dlg.AcceptButton = btnSave;
				dlg.Shown += (s, e) =>
				{
					body.AutoScrollPosition = Point.Empty;
					dlg.ActiveControl = btnClose;
				};
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}

		private static TextBox AddClassificationTextField(Control parent, string labelText, int left, int top, int width, string initialValue, bool placeholder = false)
		{
			const int horizontalInset = 30;
			Label label = new Label { Text = labelText, Left = left + horizontalInset, Top = top, AutoSize = true, ForeColor = Color.FromArgb(97, 94, 88), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
			TextBox input = new TextBox { Left = left + horizontalInset, Top = top + 21, Width = width, Height = 47, AutoSize = false, Text = initialValue, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, ForeColor = placeholder ? Color.FromArgb(145, 145, 145) : Color.FromArgb(55, 53, 49), Font = new Font("Segoe UI", 10F) };
			if (placeholder || labelText == "DESCRIPTION & ENTITLEMENTS")
			{
				input.Tag = initialValue;
				input.Enter += (s, e) => { if (input.Text == (string)input.Tag) { input.Clear(); input.ForeColor = Color.FromArgb(55, 53, 49); } };
				input.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(input.Text)) { input.Text = (string)input.Tag; input.ForeColor = Color.FromArgb(145, 145, 145); } };
			}
			parent.Controls.Add(label);
			parent.Controls.Add(input);
			return input;
		}

		private static ComboBox AddClassificationComboField(Control parent, string labelText, int left, int top, int width, string[] options)
		{
			const int horizontalInset = 30;
			Label label = new Label { Text = labelText, Left = left + horizontalInset, Top = top, AutoSize = true, ForeColor = Color.FromArgb(97, 94, 88), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
			ComboBox input = new ComboBox { Left = left + horizontalInset, Top = top + 21, Width = width, Height = 47, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = options, BackColor = Color.White, ForeColor = Color.FromArgb(55, 53, 49), Font = new Font("Segoe UI", 10F) };
			parent.Controls.Add(label);
			parent.Controls.Add(input);
			return input;
		}

		public static bool ShowRegisterFamilyDeedDialog(TahananSystemFacade facade)
		{
			using (Form dlg = new Form
			{
				Text = "Add Family & Ownership Record",
				ClientSize = new Size(642, 712),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.None,
				BackColor = Color.FromArgb(250, 248, 244),
				Font = new Font("Segoe UI", 9.5F)
			})
			{
				Color forest = Color.FromArgb(23, 65, 47);
				Color ink = Color.FromArgb(55, 53, 49);
				TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
				layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
				layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
				layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
				dlg.Controls.Add(layout);

				Panel header = new Panel { Dock = DockStyle.Fill, BackColor = forest, Margin = Padding.Empty };
				header.Controls.Add(new Label { Text = "Add Family & Ownership Record", Left = 31, Top = 24, AutoSize = true, ForeColor = Color.White, Font = new Font("Georgia", 16F, FontStyle.Bold) });
				header.Controls.Add(new Label { Text = "Register family profile and link burial plots", Left = 32, Top = 59, AutoSize = true, ForeColor = Color.FromArgb(126, 223, 180), Font = new Font("Segoe UI", 9.5F) });
				Button btnClose = new Button { Text = "×", Width = 38, Height = 38, Left = 578, Top = 28, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(220, 228, 223), BackColor = forest, Font = new Font("Segoe UI", 21F), Cursor = Cursors.Hand };
				btnClose.FlatAppearance.BorderSize = 0;
				btnClose.Click += (s, e) => dlg.Close();
				header.Controls.Add(btnClose);
				header.Resize += (s, e) => btnClose.Left = header.ClientSize.Width - btnClose.Width - 24;
				layout.Controls.Add(header, 0, 0);

				Panel body = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				layout.Controls.Add(body, 0, 1);
				TextBox txtFamily = AddReservationTextField(body, "FAMILY NAME / ESTATE *", 31, 32, 279, "e.g. Dela Cruz Family", true);
				TextBox txtRepresentative = AddReservationTextField(body, "PRIMARY REPRESENTATIVE *", 331, 32, 279, "e.g. Lourdes Dela Cruz", true);
				TextBox txtPhone = AddReservationTextField(body, "CONTACT PHONE *", 31, 124, 279, "+63 917 889 2201", true);
				TextBox txtEmail = AddReservationTextField(body, "EMAIL ADDRESS", 331, 124, 279, "family.estate@gmail.com", true);
				TextBox txtAddress = AddReservationTextField(body, "REGISTERED RESIDENCE ADDRESS", 31, 216, 579, "e.g. 142 Acacia Lane, Juna Subdivision, Matina, Davao City", true);
				TextBox txtPlotIds = AddReservationTextField(body, "LINKED PLOT IDS (COMMA-SEPARATED)", 31, 308, 579, "PLT-2026-084", true);
				TextBox txtNotes = AddReservationTextField(body, "SPECIAL STIPULATIONS / NOTES", 31, 400, 579, "e.g. Perpetual care trust fund registered.", true);
				txtNotes.Multiline = true;
				txtNotes.Height = 72;
				txtNotes.ScrollBars = ScrollBars.Vertical;

				Panel footer = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				footer.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(226, 222, 214) });
				Label previewNotice = new Label { Text = "Database unavailable — preview only. Saving is disabled.", Left = 30, Top = 5, Width = 360, Height = 18, ForeColor = Color.FromArgb(156, 83, 34), Font = new Font("Segoe UI", 8F) };
				footer.Controls.Add(previewNotice);
				Button btnCancel = new Button { Text = "Cancel", Width = 94, Height = 46, Left = 272, Top = 32, BackColor = Color.FromArgb(250, 248, 244), ForeColor = ink, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnCancel.FlatAppearance.BorderColor = Color.FromArgb(215, 211, 204);
				Button btnSave = new Button { Text = "✓  Save Family Profile", Width = 230, Height = 46, Left = 380, Top = 32, BackColor = forest, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnSave.FlatAppearance.BorderSize = 0;
				btnSave.Click += (s, e) => MessageBox.Show("The database is not connected on this device. No family information was saved.", "Preview Only", MessageBoxButtons.OK, MessageBoxIcon.Information);
				footer.Resize += (s, e) =>
				{
					btnSave.Left = footer.ClientSize.Width - btnSave.Width - 30;
					btnCancel.Left = btnSave.Left - btnCancel.Width - 14;
				};
				btnCancel.Click += (s, e) => dlg.Close();
				footer.Controls.Add(btnCancel);
				footer.Controls.Add(btnSave);
				layout.Controls.Add(footer, 0, 2);
				dlg.CancelButton = btnCancel;
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}

		public static bool ShowIssueDeedOfSaleDialog(TahananSystemFacade facade)
		{
			DataTable families = facade.GetFamiliesLookup();
			DataTable availPlots = facade.GetAvailablePlots();
			if (families.Rows.Count == 0 || availPlots.Rows.Count == 0)
			{
				MessageBox.Show("You need at least one registered family and one available plot to issue a Deed of Sale.", "TAHANAN", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return false;
			}

			using (Form dlg = CreateStyledForm("Issue Notarized Deed of Sale", 390))
			{
				ComboBox cboFam = AddComboField(dlg, "Select Registered Family:", families, "display_text", "family_id", 20);
				ComboBox cboPlot = AddComboField(dlg, "Assign Available Plot:", availPlots, "display_text", "plot_id", 75);
				TextBox txtPrice = AddTextField(dlg, "Purchase Price (₱):", 130, "45000");
				TextBox txtNotary = AddTextField(dlg, "Notary Public (Davao City):", 185, "Atty. Ramon Magsaysay Jr.");

				Button btnIssue = CreateSaveButton("Issue & Preview Notarized Deed", 255);
				btnIssue.Click += (s, e) =>
				{
					try
					{
						string deedNo = facade.IssueDeedForExistingFamily(
							Convert.ToInt32(cboFam.SelectedValue),
							Convert.ToInt32(cboPlot.SelectedValue),
							decimal.Parse(txtPrice.Text),
							txtNotary.Text);

						string certText = facade.GetDeedCertificateText(deedNo);
						MessageBox.Show(certText, $"Notarized Deed Issued — {deedNo}", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK;
						dlg.Close();
					}
					catch (Exception ex) { MessageBox.Show("Error issuing Deed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
				};
				dlg.Controls.Add(btnIssue);
				return dlg.ShowDialog() == DialogResult.OK;
			}
		}

		public static bool ShowCreateMaintenanceDialog(TahananSystemFacade facade)
		{
			DataTable plots;
			DataTable workTypes;
			DataTable priorities;
			DataTable sections;
			bool previewOnly = facade.IsPreviewMode;
			string previewMessage = previewOnly ? "Preview only — connect the database to load options and submit this order." : null;
			if (previewOnly)
			{
				plots = CreateMaintenanceLookup("plot_id", "display_text", 1, "PLT-2026-084");
				workTypes = CreateMaintenanceLookup("work_type_id", "work_type_name", 1, "Landscaping & Turf Care");
				priorities = CreateMaintenanceLookup("priority_id", "priority_name", 2, "Medium (Scheduled)");
				sections = CreateMaintenanceLookup("section_id", "section_name", 1, "Section A - St. Gabriel (Block 4)");
			}
			else
			{
				try
				{
					plots = facade.GetAllPlotsLookup();
					workTypes = facade.GetWorkTypesLookup();
					priorities = facade.GetPrioritiesLookup();
					sections = facade.GetSectionsLookup();
					if (plots.Rows.Count == 0 || workTypes.Rows.Count == 0 || priorities.Rows.Count == 0 || sections.Rows.Count == 0)
					{
						previewOnly = true;
						previewMessage = "Required inventory is empty. Preview only; saving is disabled.";
					}
				}
				catch (Exception ex)
				{
					previewOnly = true;
					previewMessage = "Database unavailable — preview only. " + ex.Message;
					plots = CreateMaintenanceLookup("plot_id", "display_text", 1, "PLT-2026-084");
					workTypes = CreateMaintenanceLookup("work_type_id", "work_type_name", 1, "Landscaping & Turf Care");
					priorities = CreateMaintenanceLookup("priority_id", "priority_name", 2, "Medium (Scheduled)");
					sections = CreateMaintenanceLookup("section_id", "section_name", 1, "Section A - St. Gabriel (Block 4)");
				}
				if (previewOnly && plots.Rows.Count == 0) plots = CreateMaintenanceLookup("plot_id", "display_text", 1, "PLT-2026-084");
				if (previewOnly && workTypes.Rows.Count == 0) workTypes = CreateMaintenanceLookup("work_type_id", "work_type_name", 1, "Landscaping & Turf Care");
				if (previewOnly && priorities.Rows.Count == 0) priorities = CreateMaintenanceLookup("priority_id", "priority_name", 2, "Medium (Scheduled)");
				if (previewOnly && sections.Rows.Count == 0) sections = CreateMaintenanceLookup("section_id", "section_name", 1, "Section A - St. Gabriel (Block 4)");
			}

			using (Form dlg = new Form
			{
				Text = "New Maintenance Order",
				ClientSize = new Size(640, 648),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.None,
				BackColor = Color.FromArgb(250, 248, 244),
				Font = new Font("Segoe UI", 9.5F)
			})
			{
				Color forest = Color.FromArgb(23, 65, 47);
				Color ink = Color.FromArgb(55, 53, 49);
				TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
				layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
				layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
				layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
				dlg.Controls.Add(layout);
				Panel header = new Panel { Dock = DockStyle.Fill, BackColor = forest, Margin = Padding.Empty };
				header.Controls.Add(new Label { Text = "New Maintenance Order", Left = 31, Top = 24, AutoSize = true, ForeColor = Color.White, Font = new Font("Georgia", 16F, FontStyle.Bold) });
				header.Controls.Add(new Label { Text = "Submit groundskeeping, stone cleaning or monument repair request", Left = 32, Top = 59, AutoSize = true, ForeColor = Color.FromArgb(126, 223, 180), Font = new Font("Segoe UI", 9.5F) });
				Button btnClose = new Button { Text = "×", Width = 38, Height = 38, Left = 578, Top = 28, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(220, 228, 223), BackColor = forest, Font = new Font("Segoe UI", 21F), Cursor = Cursors.Hand };
				btnClose.FlatAppearance.BorderSize = 0;
				btnClose.Click += (s, e) => dlg.Close();
				header.Controls.Add(btnClose);
				header.Resize += (s, e) => btnClose.Left = header.ClientSize.Width - btnClose.Width - 24;
				layout.Controls.Add(header, 0, 0);
				Panel body = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				layout.Controls.Add(body, 0, 1);
				ComboBox cboPlot = AddPlotComboField(body, "PLOT ID / LOCATION", 31, 32, 279, plots, "display_text", "plot_id");
				ComboBox cboSection = AddPlotComboField(body, "SANCTUARY SECTION", 331, 32, 279, sections, "section_name", "section_id");
				ComboBox cboType = AddPlotComboField(body, "WORK TYPE", 31, 124, 279, workTypes, "work_type_name", "work_type_id");
				ComboBox cboPriority = AddPlotComboField(body, "PRIORITY LEVEL", 331, 124, 279, priorities, "priority_name", "priority_id");
				ComboBox cboStaff = AddMaintenanceStringComboField(body, "ASSIGNED FIELD STAFF", 31, 216, 579,
					new[] { "Mateo Guinto (Head Groundskeeper)", "Sanctuary Field Crew", "Monument Repair Team" });
				TextBox txtInstructions = AddReservationTextField(body, "DETAILED WORK INSTRUCTIONS *", 31, 288, 579,
					"Describe the groundskeeping task, required equipment, or damage repair...", true);
				txtInstructions.Multiline = true;
				txtInstructions.Height = 96;
				txtInstructions.ScrollBars = ScrollBars.Vertical;
				Panel footer = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 248, 244), Margin = Padding.Empty };
				footer.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(226, 222, 214) });
				Button btnCancel = new Button { Text = "Cancel", Width = 94, Height = 46, Left = 205, Top = 24, BackColor = Color.FromArgb(250, 248, 244), ForeColor = ink, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
				btnCancel.FlatAppearance.BorderColor = Color.FromArgb(215, 211, 204);
				Button btnSave = new Button { Text = "✓  Submit Maintenance Order", Width = 296, Height = 46, Left = 313, Top = 24, BackColor = forest, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand, Enabled = !previewOnly };
				btnSave.FlatAppearance.BorderSize = 0;
				if (previewOnly)
				{
					footer.Controls.Add(new Label { Text = previewMessage, Left = 30, Top = 5, Width = 570, Height = 18, ForeColor = Color.FromArgb(156, 83, 34), Font = new Font("Segoe UI", 8F), AutoEllipsis = true });
					btnSave.Top = 32;
					btnCancel.Top = 32;
				}
				footer.Resize += (s, e) =>
				{
					btnSave.Left = footer.ClientSize.Width - btnSave.Width - 30;
					btnCancel.Left = btnSave.Left - btnCancel.Width - 14;
				};
				btnCancel.Click += (s, e) => dlg.Close();
				btnSave.Click += (s, e) =>
				{
					if (string.IsNullOrWhiteSpace(txtInstructions.Text) || txtInstructions.Text == "Describe the groundskeeping task, required equipment, or damage repair...")
					{
						MessageBox.Show("Enter detailed work instructions.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					try
					{
						string details = "Section: " + cboSection.Text + "; Assigned staff: " + cboStaff.Text + "; " + txtInstructions.Text.Trim();
						string requestCode = facade.CreateMaintenanceWorkOrder(Convert.ToInt32(cboPlot.SelectedValue), Convert.ToInt32(cboType.SelectedValue), Convert.ToInt32(cboPriority.SelectedValue), details);
						MessageBox.Show("Maintenance order submitted.\nWork Order ID: " + requestCode, "Order Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
						dlg.DialogResult = DialogResult.OK;
						dlg.Close();
					}
					catch (Exception ex)
					{
						MessageBox.Show("Could not submit maintenance order: " + ex.Message, "Submission Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				};
				footer.Controls.Add(btnCancel);
				footer.Controls.Add(btnSave);
				layout.Controls.Add(footer, 0, 2);
				dlg.CancelButton = btnCancel;
				dlg.AcceptButton = btnSave;
				Form owner = Form.ActiveForm;
				return (owner == null ? dlg.ShowDialog() : dlg.ShowDialog(owner)) == DialogResult.OK;
			}
		}

		private static DataTable CreateMaintenanceLookup(string idColumn, string nameColumn, int id, string name)
		{
			DataTable lookup = new DataTable();
			lookup.Columns.Add(idColumn, typeof(int));
			lookup.Columns.Add(nameColumn, typeof(string));
			lookup.Rows.Add(id, name);
			return lookup;
		}

		private static ComboBox AddMaintenanceStringComboField(Control parent, string labelText, int left, int top, int width, string[] options)
		{
			Label label = new Label { Text = labelText, Left = left, Top = top, AutoSize = true, ForeColor = Color.FromArgb(97, 94, 88), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
			ComboBox input = new ComboBox { Left = left, Top = top + 21, Width = width, Height = 47, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White, ForeColor = Color.FromArgb(55, 53, 49), Font = new Font("Segoe UI", 10F) };
			input.Items.AddRange(options);
			if (input.Items.Count > 0) input.SelectedIndex = 0;
			parent.Controls.Add(label);
			parent.Controls.Add(input);
			return input;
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
