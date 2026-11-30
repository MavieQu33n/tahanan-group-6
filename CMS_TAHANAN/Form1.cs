using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using CMS_TAHANAN.Patterns;

namespace CMS_TAHANAN
{
    public partial class frmDashboard : Form
    {
		private readonly TahananSystemFacade _facade = new TahananSystemFacade();

		private readonly TrustedClock trustedClock = new TrustedClock();
		private readonly System.Windows.Forms.Timer clockTimer = new System.Windows.Forms.Timer();
		private static readonly TimeZoneInfo PhilippineTimeZone = TimeZoneInfo.CreateCustomTimeZone(
			"Philippine Standard Time", TimeSpan.FromHours(8), "Philippine Standard Time", "Philippine Standard Time");

		private readonly Font navNormalFont =
			new Font("Segoe UI", 9F, FontStyle.Regular);

		private readonly Font navActiveFont =
			new Font("Segoe UI", 9F, FontStyle.Bold);

		public frmDashboard()
		{
			InitializeComponent();
			clockTimer.Interval = 1000;
			clockTimer.Tick += ClockTimer_Tick;
			FormClosed += frmDashboard_FormClosed;
			InitializeSidebarNavigation();

			btnDashboard.Click += btnDashboard_Click;
			btnBurialPlots.Click += btnBurialPlots_Click;
			btnClassification.Click += btnClassification_Click;
			btnReservations.Click += btnReservations_Click;
			btnFamilies.Click += btnFamilies_Click;
			btnMaintenance.Click += btnMaintenance_Click;
			btnPayments.Click += btnPayments_Click;
			btnReports.Click += btnReports_Click;
			btnSettings.Click += btnSettings_Click;

			WireAllModuleButtonsAndFilters();
			ShowPage(tlpDashboard);
		}
		private void WireAllModuleButtonsAndFilters()
		{
			WireActionButtonByText(pnlBurialPlotsPage, "Add", (s, e) =>
			{
				if (ActionDialogs.ShowAddPlotDialog(_facade))
				{
					LoadPlotsViaFacade();
					UpdateKpiCardsViaFacade();
				}
			});

			WireActionButtonByText(pnlReservationsPage, "Reservation", (s, e) =>
			{
				if (ActionDialogs.ShowNewReservationDialog(_facade))
				{
					BindFirstDataGrid(pnlReservationsPage, _facade.LoadReservations());
					LoadPlotsViaFacade();
					UpdateKpiCardsViaFacade();
				}
			});

			WireActionButtonByText(pnlFamiliesOwnershipPage, "Add", (s, e) =>
			{
				if (ActionDialogs.ShowRegisterFamilyDeedDialog(_facade))
				{
					BindFirstDataGrid(pnlFamiliesOwnershipPage, _facade.LoadFamiliesAndOwnership());
					LoadPlotsViaFacade();
					UpdateKpiCardsViaFacade();
				}
			});

			WireActionButtonByText(pnlMaintenancePage, "Request", (s, e) =>
			{
				if (ActionDialogs.ShowCreateMaintenanceDialog(_facade))
				{
					BindFirstDataGrid(pnlMaintenancePage, _facade.LoadMaintenanceRequests());
				}
			});

			WireActionButtonByText(pnlPaymentsPage, "Payment", (s, e) =>
			{
				if (ActionDialogs.ShowRecordPaymentDialog(_facade))
				{
					LoadPaymentsViaFacade();
					UpdateKpiCardsViaFacade();
				}
			});

			EventHandler exportHandler = (s, e) =>
			{
				using (SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV Report (*.csv)|*.csv", FileName = $"TAHANAN_Report_{DateTime.Now:yyyyMMdd}.csv" })
				{
					if (sfd.ShowDialog() == DialogResult.OK)
					{
						_facade.ExportSummaryCsvReport(sfd.FileName);
						MessageBox.Show("Report exported successfully!\n" + sfd.FileName, "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
			};
			WireActionButtonByText(pnlReportsPage, "Export", exportHandler);
			WireActionButtonByText(pnlReportsPage, "Generate", exportHandler);
			WireActionButtonByText(pnlSettingsPage, "Switch", (s, e) => PromptEmployeeLogin());
			WireActionButtonByText(pnlSettingsPage, "Sign", (s, e) => PromptEmployeeLogin());

			WireSearchBoxes(pnlBurialPlotsPage);
			WireSearchBoxes(pnlReservationsPage);
			WireSearchBoxes(pnlFamiliesOwnershipPage);
			WireSearchBoxes(pnlMaintenancePage);
			WireSearchBoxes(pnlPaymentsPage);
		}

		private void PromptEmployeeLogin()
		{
			if (ActionDialogs.ShowEmployeeSignInDialog(_facade))
			{
				ApplyRolePermissions();
				MessageBox.Show($"Welcome, {_facade.CurrentEmployeeName}!\nActive Role: {_facade.CurrentUserRole}", "Signed In", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}

		private void ApplyRolePermissions()
		{
			bool isAdmin = _facade.CurrentUserRole.Equals("Administrator", StringComparison.OrdinalIgnoreCase);
			btnBurialPlots.Visible = isAdmin;
			btnClassification.Visible = isAdmin;
			btnFamilies.Visible = isAdmin;
			btnPayments.Visible = isAdmin;
			btnReports.Visible = isAdmin;

			ShowPage(tlpDashboard);
			SetActiveNavigationButton(btnDashboard);
			UpdateKpiCardsViaFacade();
		}

		private void InitializeSidebarNavigation()
		{
			Button[] navButtons = { btnDashboard, btnBurialPlots, btnClassification, btnReservations, btnFamilies, btnMaintenance, btnPayments, btnReports, btnSettings };
			foreach (Button button in navButtons)
			{
				button.Click -= SidebarButton_Click;
				button.Click += SidebarButton_Click;
			}
			SetActiveNavigationButton(btnDashboard);
		}

		private void SidebarButton_Click(object sender, EventArgs e)
		{
			if (sender is Button clickedButton) SetActiveNavigationButton(clickedButton);
		}

		private void SetActiveNavigationButton(Button activeButton)
		{
			Button[] navButtons = { btnDashboard, btnBurialPlots, btnClassification, btnReservations, btnFamilies, btnMaintenance, btnPayments, btnReports, btnSettings };
			foreach (Button button in navButtons)
			{
				bool isActive = button == activeButton;
				button.UseVisualStyleBackColor = false;
				button.FlatStyle = FlatStyle.Flat;
				button.FlatAppearance.BorderSize = 0;
				button.BackColor = isActive ? Color.FromArgb(40, 88, 63) : Color.FromArgb(17, 49, 39);
				button.ForeColor = isActive ? Color.White : Color.FromArgb(114, 184, 165);
				button.Font = isActive ? navActiveFont : navNormalFont;
				button.FlatAppearance.MouseOverBackColor = isActive ? Color.FromArgb(40, 88, 63) : Color.FromArgb(29, 72, 55);
				button.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 88, 63);
			}
		}

		private void ShowPage(Control selectedPage)
		{
			pnlDashboard.Visible = true;
			tlpDashboard.Visible = false;
			pnlBurialPlotsPage.Visible = false;
			pnlGraveClassificationPage.Visible = false;
			pnlReservationsPage.Visible = false;
			pnlFamiliesOwnershipPage.Visible = false;
			pnlMaintenancePage.Visible = false;
			pnlPaymentsPage.Visible = false;
			pnlReportsPage.Visible = false;
			pnlSettingsPage.Visible = false;

			selectedPage.Dock = DockStyle.Fill;
			selectedPage.Visible = true;
			selectedPage.BringToFront();
		}

		private async void frmDashboard_Load(object sender, EventArgs e)
		{
			this.Hide();

			if (!ActionDialogs.ShowEmployeeSignInDialog(_facade))
			{
				Application.Exit();
				return;
			}

			ApplyRolePermissions();
			this.Show();

			lblTodayLocation.Text = "Today in Davao";
			lblMemorialDate.Text = "Synchronizing...";
			lblMemorialTime.Text = "Please wait";
			UpdateKpiCardsViaFacade();

			if (await trustedClock.SynchronizeAsync(CancellationToken.None))
			{
				UpdateClockDisplay();
				clockTimer.Start();
			}
			else
			{
				lblMemorialDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy", CultureInfo.InvariantCulture);
				lblMemorialTime.Text = DateTime.Now.ToString("hh:mm:ss tt", CultureInfo.InvariantCulture);
			}
		}

		private void ClockTimer_Tick(object sender, EventArgs e) => UpdateClockDisplay();

		private void btnDashboard_Click(object sender, EventArgs e) { ShowPage(tlpDashboard); UpdateKpiCardsViaFacade(); }
		private void btnBurialPlots_Click(object sender, EventArgs e) { ShowPage(pnlBurialPlotsPage); LoadPlotsViaFacade(); UpdateKpiCardsViaFacade(); }
		private void btnClassification_Click(object sender, EventArgs e) => ShowPage(pnlGraveClassificationPage);
		private void btnReservations_Click(object sender, EventArgs e) { ShowPage(pnlReservationsPage); try { BindFirstDataGrid(pnlReservationsPage, _facade.LoadReservations()); } catch { } UpdateKpiCardsViaFacade(); }
		private void btnFamilies_Click(object sender, EventArgs e) { ShowPage(pnlFamiliesOwnershipPage); try { BindFirstDataGrid(pnlFamiliesOwnershipPage, _facade.LoadFamiliesAndOwnership()); } catch { } }
		private void btnMaintenance_Click(object sender, EventArgs e) { ShowPage(pnlMaintenancePage); try { BindFirstDataGrid(pnlMaintenancePage, _facade.LoadMaintenanceRequests()); } catch { } }
		private void btnPayments_Click(object sender, EventArgs e) { ShowPage(pnlPaymentsPage); LoadPaymentsViaFacade(); UpdateKpiCardsViaFacade(); }
		private void btnReports_Click(object sender, EventArgs e) { ShowPage(pnlReportsPage); try { BindFirstDataGrid(pnlReportsPage, _facade.LoadAuditLogs()); } catch { } UpdateKpiCardsViaFacade(); }
		private void btnSettings_Click(object sender, EventArgs e) { ShowPage(pnlSettingsPage); try { BindFirstDataGrid(pnlSettingsPage, _facade.LoadAuditLogs()); } catch { } }

		private void LoadPlotsViaFacade() { try { BindFirstDataGrid(pnlBurialPlotsPage, _facade.LoadPlotInventory()); } catch { } }
		private void LoadPaymentsViaFacade() { try { BindFirstDataGrid(pnlPaymentsPage, _facade.LoadPaymentLedger()); } catch { } }

		private void UpdateKpiCardsViaFacade()
		{
			try
			{
				DataRow summary = _facade.LoadDashboardSummary();
				if (summary == null) return;
				string totalPlots = summary["total_plots"].ToString(), availPlots = summary["available_plots"].ToString(), occPlots = summary["occupied_plots"].ToString(), resvPlots = summary["reserved_plots"].ToString();
				decimal totalPaid = Convert.ToDecimal(summary["total_paid_collections"]);

				SetCardValueByTitle(pnlBurialPlotsPage, "TOTAL PLOTS", totalPlots);
				SetCardValueByTitle(pnlBurialPlotsPage, "AVAILABLE PLOTS", availPlots);
				SetCardValueByTitle(pnlBurialPlotsPage, "OCCUPIED PLOTS", occPlots);
				SetCardValueByTitle(pnlBurialPlotsPage, "RESERVED PLOTS", resvPlots);
				SetCardValueByTitle(pnlPaymentsPage, "TOTAL COLLECTIONS", "₱" + totalPaid.ToString("N2"));
				SetCardValueByTitle(pnlPaymentsPage, "COMPLETED TRANSACTIONS", _facade.LoadPaymentLedger().Rows.Count.ToString());
				SetCardValueByTitle(tlpDashboard, "TOTAL PLOTS", totalPlots);
				SetCardValueByTitle(tlpDashboard, "AVAILABLE", availPlots);
				SetCardValueByTitle(tlpDashboard, "OCCUPIED", occPlots);
				SetCardValueByTitle(tlpDashboard, "RESERVED", resvPlots);
				SetCardValueByTitle(tlpDashboard, "TOTAL COLLECTIONS", "₱" + totalPaid.ToString("N2"));
			}
			catch { }
		}

		private void SetCardValueByTitle(Control parent, string cardTitle, string newValue)
		{
			foreach (Control ctrl in parent.Controls)
			{
				bool hasTitle = false; Label bigValueLabel = null;
				foreach (Control child in ctrl.Controls)
				{
					if (child is Label lbl)
					{
						if (lbl.Text.Trim().Equals(cardTitle, StringComparison.OrdinalIgnoreCase)) hasTitle = true;
						else if (lbl.Font.Size >= 15F) bigValueLabel = lbl;
					}
				}
				if (hasTitle && bigValueLabel != null) { bigValueLabel.Text = newValue; return; }
				if (ctrl.HasChildren) SetCardValueByTitle(ctrl, cardTitle, newValue);
			}
		}

		private void BindFirstDataGrid(Control container, DataTable data)
		{
			foreach (Control ctrl in container.Controls)
			{
				if (ctrl is DataGridView grid)
				{
					grid.AutoGenerateColumns = false;
					grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
					int dataColIndex = 0;
					for (int i = 0; i < grid.Columns.Count && dataColIndex < data.Columns.Count; i++)
					{
						if (grid.Columns[i] is DataGridViewButtonColumn) continue;
						grid.Columns[i].DataPropertyName = data.Columns[dataColIndex].ColumnName;
						dataColIndex++;
					}
					grid.DataSource = data;
					return;
				}
				if (ctrl.HasChildren) BindFirstDataGrid(ctrl, data);
			}
		}

		private void WireSearchBoxes(Control container)
		{
			foreach (Control ctrl in container.Controls)
			{
				if (ctrl is TextBox tb)
				{
					tb.TextChanged += (s, e) =>
					{
						string q = tb.Text.Trim().Replace("'", "''");
						if (q.StartsWith("Search", StringComparison.OrdinalIgnoreCase)) return;
						FilterFirstDataGrid(container, q);
					};
				}
				if (ctrl.HasChildren) WireSearchBoxes(ctrl);
			}
		}

		private void FilterFirstDataGrid(Control container, string query)
		{
			foreach (Control ctrl in container.Controls)
			{
				if (ctrl is DataGridView grid && grid.DataSource is DataTable dt)
				{
					if (string.IsNullOrWhiteSpace(query)) dt.DefaultView.RowFilter = "";
					else
					{
						var filters = new List<string>();
						foreach (DataColumn col in dt.Columns) filters.Add($"CONVERT([{col.ColumnName}], 'System.String') LIKE '%{query}%'");
						dt.DefaultView.RowFilter = string.Join(" OR ", filters);
					}
					return;
				}
				if (ctrl.HasChildren) FilterFirstDataGrid(ctrl, query);
			}
		}

		private void WireActionButtonByText(Control parent, string keyword, EventHandler onClick)
		{
			foreach (Control ctrl in parent.Controls)
			{
				if ((ctrl is Button || (ctrl is Label && ctrl.Cursor == Cursors.Hand)) &&
					ctrl.Text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					ctrl.Click -= onClick;
					ctrl.Click += onClick;
				}
				if (ctrl.HasChildren) WireActionButtonByText(ctrl, keyword, onClick);
			}
		}

		private void UpdateClockDisplay()
		{
			DateTime davaoTime = TimeZoneInfo.ConvertTimeFromUtc(trustedClock.Now, PhilippineTimeZone);
			lblMemorialDate.Text = davaoTime.ToString("dddd, MMMM dd, yyyy", CultureInfo.InvariantCulture);
			lblMemorialTime.Text = davaoTime.ToString("hh:mm:ss tt", CultureInfo.InvariantCulture);
		}

		private void frmDashboard_FormClosed(object sender, FormClosedEventArgs e)
		{
			clockTimer.Stop();
			clockTimer.Dispose();
			trustedClock.Dispose();
		}
	}
}
