using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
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

		private readonly List<Control> _cemeteryInfoControls = new List<Control>();
		private readonly List<Control> _profileControls = new List<Control>();
		private readonly List<Control> _accountManagementControls = new List<Control>();
		private readonly List<Control> _notificationControls = new List<Control>();
		private readonly List<Control> _systemPreferenceControls = new List<Control>();		private readonly string[] _plotStatuses = { "All", "Available", "Occupied", "Reserved" };
		private readonly HashSet<string> _hiddenBurialPlotCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		private readonly Panel[] _plotSummaryCards = new Panel[4];
		private readonly Label[] _plotCardIndicators = new Label[4];
		private readonly Label[] _plotCardIcons = new Label[4];
		private string _selectedPlotStatus = "All";
		private CheckBox[] _notificationOptions;
		private TextBox[] _systemPreferenceFields;
		private string[] _savedSystemPreferenceValues;
		private bool[] _savedNotificationOptions;
		private Button btnCalendar;
		private Panel pnlStaffDashboard;
		private Panel pnlStaffCalendar;
		private Panel pnlStaffReservations;
		private Panel pnlStaffMaintenance;
		private TextBox _staffReservationSearchBox;
		private ComboBox _staffReservationStatusFilter;
		private readonly List<StaffReservationRow> _staffReservationRows = new List<StaffReservationRow>();
		private TextBox _staffMaintenanceSearchBox;
		private ComboBox _staffMaintenanceTypeFilter;
		private ComboBox _staffMaintenancePriorityFilter;
		private ComboBox _staffMaintenanceStatusFilter;
		private readonly List<StaffMaintenanceRow> _staffMaintenanceRows = new List<StaffMaintenanceRow>();
		private DateTime _staffCalendarMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
		private DateTime _staffCalendarSelectedDate = DateTime.Today;
		private string _staffCalendarFilter = "All Events";
		private string _staffCalendarSearch = string.Empty;
		private bool _staffCalendarActiveOnly;
		private TableLayoutPanel _staffCalendarDaysGrid;
		private Button[] _staffCalendarFilterButtons;
		private Label _staffCalendarMonthLabel;
		private Label _staffCalendarEventCountLabel;
		private Panel _staffCalendarAgenda;
		private TextBox _staffCalendarSearchBox;
		private Label _staffCalendarSearchHint;
		private CheckBox _staffCalendarActiveCheckBox;
		private readonly List<StaffCalendarEvent> _staffCalendarEvents = new List<StaffCalendarEvent>();
		private Label lblStaffWelcome;
		private Label lblStaffIdentity;
		private bool _isStaffUser;

		public frmDashboard()
		{
			InitializeComponent();
			InitializeGraveClassificationPresentation();
			InitializeReservationPresentation();
			clockTimer.Interval = 1000;
			clockTimer.Tick += ClockTimer_Tick;
			FormClosed += frmDashboard_FormClosed;
			InitializeSidebarNavigation();

			btnDashboard.Click += btnDashboard_Click;
			btnBurialPlots.Click += btnBurialPlots_Click;
			btnClassification.Click += btnClassification_Click;
			btnAddClassification.Click += (s, e) =>
			{
				GraveClassificationInfo classification = ActionDialogs.ShowAddClassificationDialog(_facade);
				if (classification != null) AddGraveClassificationCard(classification);
			};
			btnAddReservation.Click += btnAddReservation_Click;
			btnAddFamily.Click += btnAddFamily_Click;
			btnCreateMaintenanceRequest.Click += btnCreateMaintenanceRequest_Click;
			btnReservations.Click += btnReservations_Click;
			btnFamilies.Click += btnFamilies_Click;
			btnMaintenance.Click += btnMaintenance_Click;
			btnPayments.Click += btnPayments_Click;
			btnReports.Click += btnReports_Click;
			btnSettings.Click += btnSettings_Click;
			WireDashboardNavigationLinks();
			InitializeBurialPlotStatusNavigation();
			InitializeBurialPlotActions();
			InitializeFamiliesOwnershipActions();
			InitializeRecentRecords();

			WireAllModuleButtonsAndFilters();
			EnhanceAllPagesForDefense();
			InitializeSettingsNavigation();
			ShowPage(tlpDashboard);
		}

		private void EnhanceAllPagesForDefense()
		{
			Control[] allPages = { tlpDashboard, pnlBurialPlotsPage, pnlGraveClassificationPage, pnlReservationsPage, pnlFamiliesOwnershipPage, pnlMaintenancePage, pnlPaymentsPage, pnlReportsPage, pnlSettingsPage };
			foreach (Control p in allPages)
			{
				if (p is ScrollableControl sc) sc.AutoScroll = true;
			}

			Button btnIssueDeed = new Button
			{
				Text = "Issue Deed of Sale",
				Width = 175,
				Height = 44,
				Left = 620,
				Top = 44,
				BackColor = Color.FromArgb(40, 88, 63),
				ForeColor = Color.White,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Segoe UI", 9F, FontStyle.Bold),
				Cursor = Cursors.Hand
			};
			btnIssueDeed.FlatAppearance.BorderSize = 0;
			btnIssueDeed.Click += (s, e) =>
			{
				if (ActionDialogs.ShowIssueDeedOfSaleDialog(_facade))
				{
					BindFirstDataGrid(pnlFamiliesOwnershipPage, _facade.LoadFamiliesAndOwnership());
					LoadPlotsViaFacade();
					UpdateKpiCardsViaFacade();
					RefreshAdminDashboard();
				}
			};
			pnlFamiliesOwnershipPage.Controls.Add(btnIssueDeed);
			btnIssueDeed.BringToFront();


			WireComboAndDateFilters(pnlBurialPlotsPage);
			WireComboAndDateFilters(pnlReservationsPage);
			WireComboAndDateFilters(pnlFamiliesOwnershipPage);
			WireComboAndDateFilters(pnlMaintenancePage);
			WireComboAndDateFilters(pnlPaymentsPage);

			WireGridActionClicks(pnlMaintenancePage, "Maintenance Work Order Details");
			WireGridActionClicks(pnlFamiliesOwnershipPage, "Notarized Deed of Sale & Ownership Record");
			WireGridActionClicks(pnlReservationsPage, "Plot Reservation Details");

			WireActionButtonByText(pnlGraveClassificationPage, "Save", (s, e) =>
			{
				try
				{
					_facade.UpdateClassificationDetails("Lawn", 45000m, "1.0m x 2.44m", "Updated Classification Legal Terms");
					MessageBox.Show("Classification pricing & legal terms saved to TahananDB!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex) { MessageBox.Show("Save Error: " + ex.Message); }
			});

			WireActionButtonByText(pnlSettingsPage, "Authorize", (s, e) =>
			{
				try
				{
					string newEmp = "EMP-" + DateTime.Now.ToString("mmss");
					_facade.AuthorizeNewEmployee(newEmp, "Authorized", "Staff", $"{newEmp.ToLower()}@tahanan.local", "Sanctuary Operations", "Sanctuary Staff", "staff123");
					BindFirstDataGrid(pnlSettingsPage, _facade.LoadAuditLogs());
					MessageBox.Show($"New Employee Authorized!\nID: {newEmp}\nDefault Passcode: staff123", "Employee Authorized", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex) { MessageBox.Show("Authorization Error: " + ex.Message); }
			});

			WireActionButtonByText(pnlReportsPage, "PDF", (s, e) =>
			{
				using (SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV / Excel Report (*.csv)|*.csv", FileName = $"TAHANAN_Official_Report_{DateTime.Now:yyyyMMdd}.csv" })
				{
					if (sfd.ShowDialog() == DialogResult.OK)
					{
						_facade.ExportSummaryCsvReport(sfd.FileName);
						MessageBox.Show("Report generated cleanly!\n" + sfd.FileName, "Report Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
			});
		}


		private void WireComboAndDateFilters(Control container)
		{
			foreach (Control ctrl in container.Controls)
			{
				if (ctrl is ComboBox cb)
				{
					cb.SelectedIndexChanged += (s, e) =>
					{
						string val = cb.Text.Trim().Replace("'", "''");
						if (string.IsNullOrEmpty(val) || val.StartsWith("All", StringComparison.OrdinalIgnoreCase) || val.StartsWith("Filter", StringComparison.OrdinalIgnoreCase) || val.StartsWith("More", StringComparison.OrdinalIgnoreCase))
							FilterFirstDataGrid(container, "");
						else
							FilterFirstDataGrid(container, val);
					};
				}
				else if (ctrl is DateTimePicker dtp)
				{
					dtp.ValueChanged += (s, e) => FilterFirstDataGrid(container, dtp.Value.ToString("MM/dd/yyyy"));
				}
				if (ctrl.HasChildren) WireComboAndDateFilters(ctrl);
			}
		}

		private void WireGridActionClicks(Control container, string modalTitle)
		{
			foreach (Control ctrl in container.Controls)
			{
				if (ctrl is DataGridView grid)
				{
					grid.CellContentClick += (s, e) =>
					{
						if (e.RowIndex >= 0 && grid.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
						{
							var lines = new List<string>();
							for (int c = 0; c < grid.Columns.Count; c++)
							{
								if (grid.Columns[c] is DataGridViewButtonColumn) continue;
								lines.Add($"{grid.Columns[c].HeaderText}:  {grid.Rows[e.RowIndex].Cells[c].Value}");
							}
							MessageBox.Show(string.Join("\n", lines), "TAHANAN — " + modalTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
					};
					return;
				}
				if (ctrl.HasChildren) WireGridActionClicks(ctrl, modalTitle);
			}
		}



		private void InitializeGraveClassificationPresentation()
		{
			lblGCSection.Text = "—  LAND TENURE, TIERS & DEEDS";
			lblGCSubtitle.Text = "Configure architectural plot specifications, cadastral land parcel rights, Perpetual Care Trust endowments, and statutory sepulture deeds under Philippine memorial laws.";
			lblGCLegalTitle.Text = "Philippine Land Law & Usufructuary Cemetery Deeds";
			lblGCLegalDescription.Text = "In accordance with PD 856 (Sanitation Code of the Philippines) and HLURB Memorial Park Guidelines, cemetery plots are held via registered Perpetual Sepulture Grants and Perpetual Care Trust Deeds, legally protecting the family's perpetual ground usufruct and resting sanctity.";
			lblGCLegalBadge.Text = "⚖  HLURB Res. 941 & RA 4726 Compliant";
			lblGCLegalBadge.Width = 300;
			btnAddClassification.Width = 238;
			btnAddClassification.Height = 50;
			lblGCLegalBadge.Height = 40;
			lblGCLegalBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			lblGCLegalDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			lblGCLegalTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

			Panel emblem = new Panel
			{
				BackColor = Color.FromArgb(229, 232, 224),
				Location = new Point(24, 28),
				Size = new Size(50, 50)
			};
			emblem.Paint += (s, e) =>
			{
				using (Pen pen = new Pen(Color.FromArgb(23, 76, 56), 2F))
				{
					Graphics g = e.Graphics;
					g.SmoothingMode = SmoothingMode.AntiAlias;
					g.DrawLine(pen, 13, 19, 25, 13);
					g.DrawLine(pen, 25, 13, 37, 19);
					g.DrawLine(pen, 13, 20, 37, 20);
					g.DrawLine(pen, 16, 23, 16, 35);
					g.DrawLine(pen, 22, 23, 22, 35);
					g.DrawLine(pen, 28, 23, 28, 35);
					g.DrawLine(pen, 34, 23, 34, 35);
					g.DrawLine(pen, 12, 37, 38, 37);
					g.DrawLine(pen, 10, 40, 40, 40);
				}
			};
			pnlGCLegalBanner.Controls.Add(emblem);
			emblem.BringToFront();

			pnlGCHeader.Resize += (s, e) => PositionGraveClassificationHeader();
			pnlGCLegalBanner.Resize += (s, e) => PositionGraveClassificationLegalBanner(emblem);
			tlpGCCards.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
			PopulateGraveClassificationCard(pnlCLS004, "CLS-004", "Cremation Columbarium Niche",
				"Elegantly sculpted indoor and outdoor wall niche vaults crafted from polished white Carrara marble.",
				"0.6m x 0.6m x 0.8m", "Holds up to 4 urns with interior bronze keepsake",
				"8 available / 30 total", "Certificate of Columbarium Condominium Niche Ownership",
				"Vertical Columbarium", "₱42,000");
			PopulateGraveClassificationCard(pnlCLS005, "CLS-005", "Mausoleum / Private Crypt",
				"Exclusive architectural family mausoleum with stained glass windows, gated wrought iron door, and walk-in sanctuary.",
				"6.0m x 6.0m (36 sq.m)", "16 vaults (12 sarcophagi + 4 urn niches)",
				"1 available / 6 total", "Perpetual Sanctuary Mausoleum Ground Grant & Architectural Rights",
				"Premium Private Mausoleum", "₱750,000");
			WireGraveClassificationDocumentButtons();
			PositionGraveClassificationHeader();
			PositionGraveClassificationLegalBanner(emblem);
		}

		private void WireGraveClassificationDocumentButtons()
		{
			WireDocumentControl(lblCLS001ViewDocument, btnCLS001View,
				"CLS-001", lblCLS001Title.Text, lblCLS001DeedTitle.Text,
				lblCLS001DimensionsValue.Text, lblCLS001CapacityValue.Text, lblCLS001InventoryValue.Text,
				lblCLS001Cadastral.Text, "Presidential Decree No. 856 & HLURB Res. 941",
				lblCLS001Trust.Text, "Transferable to direct heirs via notarized Deed of Assignment",
				"Exclusive perpetual sepulture & burial monument rights", lblCLS001Price.Text);
			WireDocumentControl(lblCLS002ViewDocument, btnCLS002View,
				"CLS-002", lblCLS002Title.Text, lblCLS002DeedTitle.Text,
				lblCLS002DimensionsValue.Text, lblCLS002CapacityValue.Text, lblCLS002InventoryValue.Text,
				lblCLS002Cadastral.Text, "Presidential Decree No. 856 & HLURB Res. 941",
				lblCLS002Trust.Text, "Transferable to family heirs via registered Deed of Assignment",
				"Multiple family interments and approved memorial monument rights", lblCLS002Price.Text);
			WireDocumentControl(lblCLS003ViewDocument, btnCLS003View,
				"CLS-003", lblCLS003Title.Text, lblCLS003DeedTitle.Text,
				lblCLS003DimensionsValue.Text, lblCLS003CapacityValue.Text, lblCLS003InventoryValue.Text,
				lblCLS003Cadastral.Text, "Presidential Decree No. 856 & HLURB Res. 941",
				lblCLS003Trust.Text, "Transferable to direct heirs via registered land assignment",
				"Garden interment and personal granite memorial ledger rights", lblCLS003Price.Text);
			WireGeneratedDocumentControl(pnlCLS004,
				"CLS-004", "Cremation Columbarium Niche", "Certificate of Columbarium Condominium Niche Ownership",
				"0.6m x 0.6m x 0.8m", "Holds up to 4 urns with interior bronze keepsake",
				"8 available / 30 total", "Vertical Columbarium",
				"Presidential Decree No. 856 & HLURB Res. 941", "Trust Protected",
				"Transferable to direct heirs via notarized Deed of Assignment",
				"Columbarium niche and urn interment rights", "₱42,000");
			WireGeneratedDocumentControl(pnlCLS005,
				"CLS-005", "Mausoleum / Private Crypt", "Perpetual Sanctuary Mausoleum Ground Grant & Architectural Rights",
				"6.0m x 6.0m (36 sq.m)", "16 vaults (12 sarcophagi + 4 urn niches)",
				"1 available / 6 total", "Premium Private Mausoleum",
				"Presidential Decree No. 856 & HLURB Res. 941", "Trust Protected",
				"Transferable to direct heirs via notarized architectural mausoleum grant",
				"Private crypt, mausoleum, and family interment rights", "₱750,000");
		}

		private void AddGraveClassificationCard(GraveClassificationInfo classification)
		{
			int cardIndex = tlpGCCards.Controls.Count;
			int row = cardIndex / tlpGCCards.ColumnCount;
			int column = cardIndex % tlpGCCards.ColumnCount;
			if (row >= tlpGCCards.RowCount)
			{
				tlpGCCards.RowStyles.Add(new RowStyle(SizeType.Absolute, 550F));
				tlpGCCards.RowCount = row + 1;
				tlpGCContent.RowStyles[2].Height = tlpGCCards.RowCount * 550F;
				tlpGCContent.Height = 303 + tlpGCCards.RowCount * 550;
			}

			string code = "CLS-" + (cardIndex + 1).ToString("D3");
			string price = "₱" + classification.Price.ToString("N0", CultureInfo.InvariantCulture);
			Panel card = new Panel
			{
				BackColor = Color.FromArgb(237, 233, 221),
				BorderStyle = BorderStyle.FixedSingle,
				Dock = DockStyle.Fill,
				Margin = new Padding(10),
				Padding = new Padding(20),
				Name = "pnl" + code.Replace("-", string.Empty),
				Size = new Size(334, 530)
			};
			tlpGCCards.Controls.Add(card, column, row);
			const string inventory = "No inventory recorded";
			PopulateGraveClassificationCard(card, code, classification.Name, classification.Description,
				classification.Dimensions, classification.Capacity, inventory,
				classification.Deed, classification.CadastralClass, price, classification.Active);
			WireGeneratedDocumentControl(card, code, classification.Name, classification.Deed,
				classification.Dimensions, classification.Capacity, inventory,
				classification.CadastralClass, classification.Laws, classification.Trust,
				classification.Transferability, classification.IntermentRights, price);
		}

		private void WireGeneratedDocumentControl(Panel card, string code, string title, string deedTitle,
			string dimensions, string capacity, string inventory, string cadastral, string laws, string trust,
			string transferability, string intermentRights, string price)
		{
			WireGeneratedDocumentControlRecursive(card, code, title, deedTitle, dimensions, capacity,
				inventory, cadastral, laws, trust, transferability, intermentRights, price);
		}

		private void WireGeneratedDocumentControlRecursive(Control parent, string code, string title,
			string deedTitle, string dimensions, string capacity, string inventory, string cadastral,
			string laws, string trust, string transferability, string intermentRights, string price)
		{
			foreach (Control control in parent.Controls)
			{
				if (control is Label label && label.Text == "View Document →")
				{
					label.Cursor = Cursors.Hand;
					label.Click += (s, e) => ActionDialogs.ShowClassificationDocumentDialog(
						code, title, deedTitle, dimensions, capacity, inventory, cadastral, laws,
						trust, transferability, intermentRights, price);
				}
				else if (control is Button action && action.Text == "◉")
				{
					action.Cursor = Cursors.Hand;
					action.Click += (s, e) => ActionDialogs.ShowClassificationDocumentDialog(
						code, title, deedTitle, dimensions, capacity, inventory, cadastral, laws,
						trust, transferability, intermentRights, price);
				}
				if (control.HasChildren)
					WireGeneratedDocumentControlRecursive(control, code, title, deedTitle, dimensions,
						capacity, inventory, cadastral, laws, trust, transferability, intermentRights, price);
			}
		}

		private void WireDocumentControl(Control documentLink, Control eyeButton,
			string code, string title, string deedTitle, string dimensions, string capacity,
			string inventory, string cadastral, string laws, string trust,
			string transferability, string intermentRights, string price)
		{
			EventHandler openDocument = (s, e) => ActionDialogs.ShowClassificationDocumentDialog(
				code, title, deedTitle, dimensions, capacity, inventory, cadastral, laws,
				trust, transferability, intermentRights, price);
			documentLink.Cursor = Cursors.Hand;
			documentLink.Click -= openDocument;
			documentLink.Click += openDocument;
			if (eyeButton != null)
			{
				eyeButton.Cursor = Cursors.Hand;
				eyeButton.Click -= openDocument;
				eyeButton.Click += openDocument;
			}
		}

		private void PopulateGraveClassificationCard(Panel card, string code, string title, string description,
			string dimensions, string capacity, string inventory, string deedTitle, string cadastral, string price, bool active = true)
		{
			card.Controls.Clear();

			Label codeLabel = new Label
			{
				Text = code,
				Location = new Point(30, 30),
				Size = new Size(100, 20),
				Font = new Font("Segoe UI", 7.8F),
				ForeColor = Color.FromArgb(100, 120, 110),
				BackColor = Color.Transparent
			};

			Panel status = new Panel
			{
				Anchor = AnchorStyles.Top | AnchorStyles.Right,
				BackColor = active ? Color.FromArgb(209, 247, 230) : Color.FromArgb(232, 229, 222),
				Location = new Point(card.ClientSize.Width - 98, 25),
				Size = new Size(78, 26)
			};
			status.Controls.Add(new Label
			{
				Text = active ? "● Active" : "● Inactive",
				Dock = DockStyle.Fill,
				Font = new Font("Segoe UI", 7.8F),
				ForeColor = active ? Color.FromArgb(0, 105, 77) : Color.FromArgb(100, 95, 85),
				TextAlign = ContentAlignment.MiddleCenter
			});

			Label titleLabel = new Label
			{
				Text = title,
				Location = new Point(30, 78),
				Size = new Size(card.ClientSize.Width - 60, 32),
				Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
				AutoEllipsis = true,
				Font = new Font("Georgia", 15F, FontStyle.Bold),
				ForeColor = Color.FromArgb(30, 48, 40),
				BackColor = Color.Transparent
			};

			Label descriptionLabel = new Label
			{
				Text = description,
				Location = new Point(30, 135),
				Size = new Size(card.ClientSize.Width - 60, 48),
				Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
				Font = new Font("Segoe UI", 7.8F),
				ForeColor = Color.FromArgb(65, 78, 69),
				BackColor = Color.Transparent
			};

			Panel divider1 = new Panel
			{
				BackColor = Color.FromArgb(220, 215, 201),
				Location = new Point(20, 200),
				Size = new Size(card.ClientSize.Width - 40, 1),
				Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
			};

			TableLayoutPanel specifications = new TableLayoutPanel
			{
				Location = new Point(20, 205),
				Size = new Size(card.ClientSize.Width - 40, 120),
				Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
				ColumnCount = 2,
				RowCount = 3,
				BackColor = Color.Transparent
			};
			specifications.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
			specifications.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
			for (int i = 0; i < 3; i++) specifications.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
			AddSpecificationRow(specifications, 0, "Dimensions:", dimensions);
			AddSpecificationRow(specifications, 1, "Capacity:", capacity);
			AddSpecificationRow(specifications, 2, "Active Inventory:", inventory);

			Panel divider2 = new Panel
			{
				BackColor = Color.FromArgb(220, 215, 201),
				Location = new Point(20, 330),
				Size = new Size(card.ClientSize.Width - 40, 1),
				Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
			};

			Panel deed = new Panel
			{
				BackColor = Color.FromArgb(250, 248, 242),
				Location = new Point(20, 342),
				Size = new Size(card.ClientSize.Width - 40, 112),
				Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
				Padding = new Padding(10, 8, 10, 8)
			};
			Label deedHeading = new Label
			{
				Text = "▤  Legal Deed Title:",
				Location = new Point(10, 8),
				Size = new Size(deed.Width - 120, 24),
				Font = new Font("Segoe UI", 7.8F),
				ForeColor = Color.FromArgb(100, 120, 110),
				AutoEllipsis = true
			};
			Label viewDocument = new Label
			{
				Text = "View Document →",
				Anchor = AnchorStyles.Top | AnchorStyles.Right,
				Location = new Point(deed.Width - 118, 8),
				Size = new Size(108, 24),
				Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
				ForeColor = Color.FromArgb(23, 65, 47),
				TextAlign = ContentAlignment.MiddleRight
			};
			Label deedTitleLabel = new Label
			{
				Text = deedTitle,
				Location = new Point(10, 34),
				Size = new Size(deed.Width - 20, 30),
				Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
				Font = new Font("Segoe UI", 9F, FontStyle.Bold),
				ForeColor = Color.FromArgb(30, 48, 40),
				AutoEllipsis = true
			};
			Label cadastralLabel = new Label
			{
				Text = "Cadastral: " + cadastral,
				Location = new Point(10, 72),
				Size = new Size(deed.Width - 105, 30),
				Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
				Font = new Font("Segoe UI", 7.8F),
				ForeColor = Color.FromArgb(65, 78, 69),
				AutoEllipsis = true
			};
			Label trustLabel = new Label
			{
				Text = "Trust Protected",
				Anchor = AnchorStyles.Top | AnchorStyles.Right,
				Location = new Point(deed.Width - 112, 72),
				Size = new Size(102, 30),
				Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
				ForeColor = Color.FromArgb(0, 105, 77),
				TextAlign = ContentAlignment.MiddleRight
			};
			deed.Controls.AddRange(new Control[] { deedHeading, viewDocument, deedTitleLabel, cadastralLabel, trustLabel });

			Label priceHeading = new Label
			{
				Text = "GROUND VALUATION PRICE",
				Location = new Point(30, 467),
				Size = new Size(220, 20),
				Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
				Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
				ForeColor = Color.FromArgb(100, 120, 110)
			};
			Label priceLabel = new Label
			{
				Text = price,
				Location = new Point(28, 488),
				Size = new Size(180, 38),
				Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
				Font = new Font("Georgia", 19.8F, FontStyle.Bold),
				ForeColor = Color.FromArgb(15, 72, 52)
			};

			FlowLayoutPanel actions = new FlowLayoutPanel
			{
				Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
				Location = new Point(card.ClientSize.Width - 168, 478),
				Size = new Size(145, 40),
				WrapContents = false,
				Margin = Padding.Empty,
				BackColor = Color.Transparent
			};
			foreach (string actionText in new[] { "⚖", "◉", "🗑" })
			{
				Button action = new Button
				{
					Text = actionText,
					Size = new Size(32, 32),
					FlatStyle = FlatStyle.Flat,
					Font = new Font("Segoe UI", 13.2F),
					ForeColor = actionText == "⚖" ? Color.FromArgb(23, 65, 47) : Color.FromArgb(75, 85, 78),
					Cursor = Cursors.Hand,
					Margin = new Padding(2)
				};
				action.FlatAppearance.BorderSize = 0;
				actions.Controls.Add(action);
			}

			card.Controls.AddRange(new Control[]
			{
				actions, priceLabel, priceHeading, deed, divider2, specifications, divider1,
				descriptionLabel, titleLabel, status, codeLabel
			});
		}

		private void AddSpecificationRow(TableLayoutPanel specifications, int row, string labelText, string valueText)
		{
			Label label = new Label
			{
				Text = labelText,
				Dock = DockStyle.Fill,
				Font = new Font("Segoe UI", 7.8F),
				ForeColor = Color.FromArgb(116, 139, 124),
				TextAlign = ContentAlignment.MiddleLeft
			};
			Label value = new Label
			{
				Text = valueText,
				Dock = DockStyle.Fill,
				Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
				ForeColor = Color.FromArgb(30, 48, 40),
				TextAlign = ContentAlignment.MiddleRight,
				AutoEllipsis = true
			};
			specifications.Controls.Add(label, 0, row);
			specifications.Controls.Add(value, 1, row);
		}

		private void PositionGraveClassificationHeader()
		{
			btnAddClassification.Left = pnlGCHeader.ClientSize.Width - btnAddClassification.Width - 2;
			btnAddClassification.Top = 50;
			lblGCSubtitle.AutoSize = false;
			lblGCSubtitle.Top = 101;
			lblGCSubtitle.Height = 48;
			lblGCSubtitle.Width = Math.Max(250, btnAddClassification.Left - 16);
		}

		private void PositionGraveClassificationLegalBanner(Control emblem)
		{
			int badgeLeft = pnlGCLegalBanner.ClientSize.Width - lblGCLegalBadge.Width - 24;
			lblGCLegalBadge.Left = badgeLeft;
			lblGCLegalBadge.Top = (pnlGCLegalBanner.ClientSize.Height - lblGCLegalBadge.Height) / 2;
			lblGCLegalTitle.Left = 75;
			lblGCLegalTitle.Top = 20;
			lblGCLegalTitle.Width = Math.Max(200, badgeLeft - lblGCLegalTitle.Left - 18);
			lblGCLegalDescription.Left = 75;
			lblGCLegalDescription.Top = 52;
			lblGCLegalDescription.Width = Math.Max(200, badgeLeft - lblGCLegalDescription.Left - 18);
			emblem.Left = 24;
			emblem.Top = (pnlGCLegalBanner.ClientSize.Height - emblem.Height) / 2;
		}

		private void InitializeReservationPresentation()
		{
			btnAddReservation.Width = 228;
			btnAddReservation.Height = 50;
			btnAddReservation.Top = 32;
			pnlRSVHeader.Resize += (s, e) => btnAddReservation.Left = pnlRSVHeader.ClientSize.Width - btnAddReservation.Width - 2;
			btnAddReservation.Left = pnlRSVHeader.ClientSize.Width - btnAddReservation.Width - 2;

			pnlRSVRegistry.BackColor = Color.FromArgb(250, 249, 245);
			txtReservationSearch.BackColor = Color.White;
			txtReservationSearch.ForeColor = Color.FromArgb(160, 150, 135);
			txtReservationSearch.BorderStyle = BorderStyle.FixedSingle;
			txtReservationSearch.Text = "Search applicant name, plot ID, phone...";
			txtReservationSearch.GotFocus += (s, e) =>
			{
				if (txtReservationSearch.Text.StartsWith("Search ", StringComparison.OrdinalIgnoreCase))
				{
					txtReservationSearch.Text = string.Empty;
					txtReservationSearch.ForeColor = Color.FromArgb(47, 60, 52);
				}
			};
			txtReservationSearch.LostFocus += (s, e) =>
			{
				if (string.IsNullOrWhiteSpace(txtReservationSearch.Text))
				{
					txtReservationSearch.ForeColor = Color.FromArgb(160, 150, 135);
					txtReservationSearch.Text = "Search applicant name, plot ID, phone...";
				}
			};
			cmbReservationStatus.SelectedIndex = 0;
			cmbReservationStatus.BackColor = Color.White;
			cmbReservationStatus.FlatStyle = FlatStyle.Standard;

			colReservationID.DataPropertyName = "reservation_code";
			colApplicantName.DataPropertyName = "applicant_full_name";
			colReservedPlot.DataPropertyName = "plot_code";
			colReservedOn.DataPropertyName = "reserved_date";
			colExpirationDate.DataPropertyName = "expiry_date";
			colReservationStatus.DataPropertyName = "status";
			colReservationActions.DataPropertyName = string.Empty;

			dgvReservations.BackgroundColor = Color.FromArgb(250, 249, 245);
			dgvReservations.GridColor = Color.FromArgb(225, 220, 209);
			dgvReservations.BorderStyle = BorderStyle.None;
			dgvReservations.EnableHeadersVisualStyles = false;
			dgvReservations.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
			dgvReservations.ColumnHeadersHeight = 38;
			dgvReservations.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
			{
				Alignment = DataGridViewContentAlignment.MiddleLeft,
				BackColor = Color.FromArgb(237, 233, 221),
				ForeColor = Color.FromArgb(94, 100, 94),
				Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
				SelectionBackColor = Color.FromArgb(237, 233, 221),
				SelectionForeColor = Color.FromArgb(94, 100, 94),
				WrapMode = DataGridViewTriState.False
			};
			dgvReservations.DefaultCellStyle = new DataGridViewCellStyle
			{
				Alignment = DataGridViewContentAlignment.MiddleLeft,
				BackColor = Color.FromArgb(250, 249, 245),
				ForeColor = Color.FromArgb(47, 60, 52),
				Font = new Font("Segoe UI", 8.5F),
				SelectionBackColor = Color.FromArgb(230, 238, 233),
				SelectionForeColor = Color.FromArgb(47, 60, 52),
				WrapMode = DataGridViewTriState.False
			};
			dgvReservations.RowTemplate.Height = 65;
			dgvReservations.RowHeadersVisible = false;
			dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgvReservations.MultiSelect = false;
			dgvReservations.CellPainting += dgvReservations_CellPainting;
			dgvReservations.CellMouseClick += dgvReservations_CellMouseClick;
			dgvReservations.CellFormatting += dgvReservations_CellFormatting;
			dgvReservations.CellMouseMove += (s, e) =>
			{
				dgvReservations.Cursor = e.RowIndex >= 0 && e.ColumnIndex == colReservationActions.Index
					? Cursors.Hand
					: Cursors.Default;
			};
		}

		private void dgvReservations_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.RowIndex < 0) return;
			if (e.ColumnIndex == colReservedOn.Index || e.ColumnIndex == colExpirationDate.Index)
			{
				DateTime date;
				if (e.Value != null && DateTime.TryParse(e.Value.ToString(), out date))
				{
					e.Value = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
					e.FormattingApplied = true;
				}
			}
		}

		private void dgvReservations_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
		{
			if (e.RowIndex < 0) return;

			if (e.ColumnIndex == colReservationStatus.Index)
			{
				e.Handled = true;
				e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
				string status = e.Value?.ToString() ?? string.Empty;
				if (status == string.Empty) return;

				Color backColor;
				Color foreColor;
				if (status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
				{
					backColor = Color.FromArgb(255, 240, 180);
					foreColor = Color.FromArgb(150, 85, 0);
				}
				else if (status.Equals("Complete", StringComparison.OrdinalIgnoreCase) || status.Equals("Completed", StringComparison.OrdinalIgnoreCase) || status.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) || status.Equals("Active", StringComparison.OrdinalIgnoreCase))
				{
					backColor = Color.FromArgb(205, 246, 228);
					foreColor = Color.FromArgb(0, 105, 77);
				}
				else
				{
					backColor = Color.FromArgb(255, 222, 232);
					foreColor = Color.FromArgb(165, 0, 61);
				}

				string text = "  " + (char)0x25CF + "  " + status + "  ";
				Font badgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
				Size size = TextRenderer.MeasureText(text, badgeFont);
				Rectangle badge = new Rectangle(e.CellBounds.Left + 4, e.CellBounds.Top + (e.CellBounds.Height - size.Height - 8) / 2,
					size.Width + 8, size.Height + 8);
				using (SolidBrush badgeBrush = new SolidBrush(backColor)) e.Graphics.FillRectangle(badgeBrush, badge);
				TextRenderer.DrawText(e.Graphics, text, badgeFont, badge, foreColor,
					TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
			}
			else if (e.ColumnIndex == colReservationActions.Index)
			{
				e.Handled = true;
				e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
				string status = dgvReservations.Rows[e.RowIndex].Cells[colReservationStatus.Index].Value?.ToString() ?? string.Empty;
				bool pending = status.Equals("Pending", StringComparison.OrdinalIgnoreCase);
				int eyeWidth = 34;
				int confirmWidth = pending ? 88 : 0;
				int cancelWidth = pending ? 70 : 0;
				int totalWidth = eyeWidth + confirmWidth + cancelWidth;
				int left = e.CellBounds.Left + Math.Max(2, (e.CellBounds.Width - totalWidth) / 2);
				int top = e.CellBounds.Top + (e.CellBounds.Height - 28) / 2;

				DrawReservationAction(e.Graphics, new Rectangle(left, top, eyeWidth - 4, 28), "", Color.Transparent, Color.FromArgb(85, 91, 84), true);
				if (pending)
				{
					DrawReservationAction(e.Graphics, new Rectangle(left + eyeWidth, top, confirmWidth - 4, 28), "\u2713  Confirm", Color.FromArgb(0, 111, 80), Color.White, false);
					DrawReservationAction(e.Graphics, new Rectangle(left + eyeWidth + confirmWidth, top, cancelWidth - 4, 28), "\u2298  Cancel", Color.FromArgb(190, 0, 57), Color.White, false);
				}
			}
		}

		private static void DrawReservationAction(Graphics graphics, Rectangle bounds, string text, Color backColor, Color foreColor, bool eyeOnly)
		{
			using (GraphicsPath path = new GraphicsPath())
			{
				int radius = 7;
				path.AddArc(bounds.X, bounds.Y, radius * 2, radius * 2, 180, 90);
				path.AddArc(bounds.Right - radius * 2, bounds.Y, radius * 2, radius * 2, 270, 90);
				path.AddArc(bounds.Right - radius * 2, bounds.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
				path.AddArc(bounds.X, bounds.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
				path.CloseFigure();
				using (SolidBrush brush = new SolidBrush(backColor)) graphics.FillPath(brush, path);
			}

			if (eyeOnly)
			{
				using (Font font = new Font("Segoe UI Symbol", 10F))
					TextRenderer.DrawText(graphics, "\u25C9", font, bounds, foreColor,
						TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
			}
			else
			{
				TextRenderer.DrawText(graphics, text, new Font("Segoe UI", 7.5F, FontStyle.Bold), bounds, foreColor,
					TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
			}
		}

		private void dgvReservations_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex != colReservationActions.Index) return;
			DataGridViewRow row = dgvReservations.Rows[e.RowIndex];
			string status = row.Cells[colReservationStatus.Index].Value?.ToString() ?? string.Empty;
			bool pending = status.Equals("Pending", StringComparison.OrdinalIgnoreCase);
			Rectangle bounds = dgvReservations.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
			int eyeWidth = 34;
			int confirmWidth = pending ? 88 : 0;
			int totalWidth = eyeWidth + confirmWidth + (pending ? 70 : 0);
			int left = Math.Max(2, (bounds.Width - totalWidth) / 2);
			int x = e.Location.X;

			if (x < left + eyeWidth)
			{
				ShowReservationDetailsFromGrid(row);
			}
			else if (pending && x < left + eyeWidth + confirmWidth)
				ConfirmReservationFromGrid(row);
			else if (pending)
				CancelReservationFromGrid(row);
		}

		private void ShowReservationDetailsFromGrid(DataGridViewRow row)
		{
			string phone = row.DataBoundItem is DataRowView reservationData && reservationData.Row.Table.Columns.Contains("contact_phone")
				? reservationData["contact_phone"]?.ToString() ?? string.Empty
				: string.Empty;
			if (string.IsNullOrWhiteSpace(phone))
				phone = "+63 917 555 0192";

			ActionDialogs.ShowReservationDetailsDialog(
				row.Cells[colReservationID.Index].Value?.ToString() ?? string.Empty,
				row.Cells[colApplicantName.Index].Value?.ToString() ?? string.Empty,
				row.Cells[colReservedPlot.Index].Value?.ToString() ?? string.Empty,
				"Section & St. Michael",
				phone,
				row.Cells[colExpirationDate.Index].Value?.ToString() ?? string.Empty);
		}

		private void ConfirmReservationFromGrid(DataGridViewRow row)
		{
			string reservationCode = row.Cells[colReservationID.Index].Value?.ToString() ?? string.Empty;
			if (string.IsNullOrWhiteSpace(reservationCode)) return;
			if (MessageBox.Show("Confirm reservation " + reservationCode + "?", "Confirm Reservation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				try
				{
					_facade.UpdateReservationStatus(reservationCode, "Complete");
					BindFirstDataGrid(pnlReservationsPage, _facade.LoadReservations());
					UpdateKpiCardsViaFacade();
				}
				catch (Exception ex) { MessageBox.Show("Could not confirm the reservation: " + ex.Message, "Confirmation Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}
		}

		private void CancelReservationFromGrid(DataGridViewRow row)
		{
			string reservationCode = row.Cells[colReservationID.Index].Value?.ToString() ?? string.Empty;
			if (string.IsNullOrWhiteSpace(reservationCode)) return;
			if (MessageBox.Show("Cancel reservation " + reservationCode + " and release the plot?", "Cancel Reservation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				try
				{
					_facade.UpdateReservationStatus(reservationCode, "Cancelled", true);
					BindFirstDataGrid(pnlReservationsPage, _facade.LoadReservations());
					LoadPlotsViaFacade();
					UpdateKpiCardsViaFacade();
				}
				catch (Exception ex) { MessageBox.Show("Could not cancel the reservation: " + ex.Message, "Cancellation Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}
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
				string message = _facade.IsPreviewMode
					? "Preview mode is active. Sample data only; database actions are unavailable."
					: $"Welcome, {_facade.CurrentEmployeeName}!\nActive Role: {_facade.CurrentUserRole}";
				MessageBox.Show(message, _facade.IsPreviewMode ? "Preview Only" : "Signed In", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}

		private void ApplyRolePermissions()
		{
			bool isAdmin = _facade.CurrentUserRole.Equals("Administrator", StringComparison.OrdinalIgnoreCase);
			bool previewOnly = _facade.IsPreviewMode;
			_isStaffUser = !isAdmin;
			btnBurialPlots.Visible = isAdmin && !previewOnly;
			btnClassification.Visible = isAdmin && !previewOnly;
			btnFamilies.Visible = isAdmin && !previewOnly;
			btnPayments.Visible = isAdmin && !previewOnly;
			btnReports.Visible = isAdmin && !previewOnly;
			btnSettings.Visible = isAdmin && !previewOnly;
			btnReservations.Visible = true;
			btnMaintenance.Visible = true;
			if (btnCalendar != null)
			{
				btnCalendar.Visible = _isStaffUser;
				if (_isStaffUser) btnReservations.Location = new Point(10, btnCalendar.Bottom + 4);
				else btnReservations.Location = new Point(10, 176);
				if (_isStaffUser) btnMaintenance.Location = new Point(10, btnReservations.Bottom + 4);
				else btnMaintenance.Location = new Point(10, 260);
			}
			EnsureStaffPages();
			if (lblStaffWelcome != null) lblStaffWelcome.Text = "Welcome, " + _facade.CurrentEmployeeName.Split(' ')[0];
			if (lblStaffIdentity != null) lblStaffIdentity.Text = _facade.CurrentUserRole + "  ·  " + _facade.CurrentEmployeeNo + "  ·  Davao" + (previewOnly ? "  ·  PREVIEW ONLY" : string.Empty);

			ShowPage(_isStaffUser ? pnlStaffDashboard : tlpDashboard);
			SetActiveNavigationButton(btnDashboard);
			if (isAdmin) RefreshAdminDashboard();

		}

		private void InitializeSidebarNavigation()
		{
			Button[] navButtons = { btnDashboard, btnBurialPlots, btnClassification, btnReservations, btnFamilies, btnMaintenance, btnPayments, btnReports, btnSettings };
			foreach (Button button in navButtons)
			{
				button.Click -= SidebarButton_Click;
				button.Click += SidebarButton_Click;
			}

			Button btnSignOut = new Button
			{
				Name = "btnSignOut",
				Text = "↪  Sign Out",
				Location = new Point(10, pnlSidebar.ClientSize.Height - 168),
				Size = new Size(170, 34),
				Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
				BackColor = Color.Transparent,
				ForeColor = Color.FromArgb(126, 223, 180),
				FlatStyle = FlatStyle.Flat,
				Font = navNormalFont,
				TextAlign = ContentAlignment.MiddleLeft,
				Cursor = Cursors.Hand,
				UseVisualStyleBackColor = false
			};
			btnSignOut.FlatAppearance.BorderSize = 0;
			btnSignOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 88, 63);
			btnSignOut.Click += btnSignOut_Click;
			pnlSidebar.Controls.Add(btnSignOut);

			Panel sidebarDecoration = new Panel
			{
				Name = "sidebarDecoration",
				Size = new Size(170, 116),
				BackColor = Color.Transparent,
				Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
			};
			Panel leafBadge = new Panel { Location = new Point(0, 4), Size = new Size(36, 36), BackColor = Color.FromArgb(17, 74, 56) };
			leafBadge.Paint += (s, e) =>
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (SolidBrush badgeBrush = new SolidBrush(leafBadge.BackColor))
				using (SolidBrush leafBrush = new SolidBrush(Color.FromArgb(0, 190, 145)))
				using (Pen leafPen = new Pen(Color.FromArgb(0, 190, 145), 1.5F))
				using (GraphicsPath leaf = new GraphicsPath())
				{
					e.Graphics.FillEllipse(badgeBrush, 0, 0, leafBadge.Width - 1, leafBadge.Height - 1);
					leaf.AddBezier(10, 21, 10, 12, 19, 8, 26, 10);
					leaf.AddBezier(26, 10, 27, 18, 22, 25, 13, 25);
					leaf.CloseFigure();
					e.Graphics.FillPath(leafBrush, leaf);
					e.Graphics.DrawLine(leafPen, 11, 25, 23, 13);
				}
			};
			Panel divider = new Panel { Left = 44, Top = 21, Width = 126, Height = 1, BackColor = Color.FromArgb(40, 88, 63), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
			Label sidebarMotto = new Label
			{
				Text = "Preserving memories, one record at a time.",
				Left = 0,
				Top = 57,
				Width = 170,
				Height = 48,
				ForeColor = Color.FromArgb(126, 223, 180),
				Font = new Font("Georgia", 9.5F, FontStyle.Italic)
			};
			sidebarDecoration.Controls.Add(leafBadge);
			sidebarDecoration.Controls.Add(divider);
			sidebarDecoration.Controls.Add(sidebarMotto);
			sidebarDecoration.Location = new Point(10, pnlSidebar.ClientSize.Height - sidebarDecoration.Height - 10);
			pnlSidebar.Controls.Add(sidebarDecoration);
			pnlSidebar.Resize += (s, e) =>
			{
				sidebarDecoration.Width = pnlSidebar.ClientSize.Width - 20;
				sidebarDecoration.Left = 10;
				sidebarDecoration.Top = pnlSidebar.ClientSize.Height - sidebarDecoration.Height - 10;
				btnSignOut.Top = sidebarDecoration.Top - btnSignOut.Height - 8;
				sidebarMotto.Width = sidebarDecoration.ClientSize.Width;
				divider.Width = Math.Max(20, sidebarDecoration.ClientSize.Width - divider.Left);
			};

			btnCalendar = new Button
			{
				Name = "btnCalendar",
				Text = "▦  Calendar",
				Location = new Point(10, btnDashboard.Bottom + 8),
				Size = new Size(170, 34),
				BackColor = Color.Transparent,
				ForeColor = Color.FromArgb(114, 184, 165),
				FlatStyle = FlatStyle.Flat,
				Font = navNormalFont,
				TextAlign = ContentAlignment.MiddleLeft,
				Cursor = Cursors.Hand,
				UseVisualStyleBackColor = false,
				Visible = false
			};
			btnCalendar.FlatAppearance.BorderSize = 0;
			btnCalendar.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 72, 55);
			btnCalendar.Click += (s, e) => { ShowPage(pnlStaffCalendar); SetActiveNavigationButton(btnCalendar); };
			btnCalendar.Click += SidebarButton_Click;
			pnlSidebar.Controls.Add(btnCalendar);
			SetActiveNavigationButton(btnDashboard);
		}

		private void btnSignOut_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Sign out of TAHANAN and return to the sign-in screen?", "Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
				return;

			Hide();
			if (ActionDialogs.ShowEmployeeSignInDialog(_facade))
			{
				ApplyRolePermissions();
				MessageBox.Show($"Welcome, {_facade.CurrentEmployeeName}!\nActive Role: {_facade.CurrentUserRole}", "Signed In", MessageBoxButtons.OK, MessageBoxIcon.Information);
				Show();
				return;
			}

			Application.Exit();
		}

		private void SidebarButton_Click(object sender, EventArgs e)
		{
			if (sender is Button clickedButton) SetActiveNavigationButton(clickedButton);
		}

		private void WireDashboardNavigationLinks()
		{
			EventHandler burialPlotsHandler = (s, e) =>
			{
				SetActiveNavigationButton(btnBurialPlots);
				btnBurialPlots_Click(btnBurialPlots, EventArgs.Empty);
			};
			EventHandler reservationsHandler = (s, e) =>
			{
				SetActiveNavigationButton(btnReservations);
				btnReservations_Click(btnReservations, EventArgs.Empty);
			};
			EventHandler paymentsHandler = (s, e) =>
			{
				SetActiveNavigationButton(btnPayments);
				btnPayments_Click(btnPayments, EventArgs.Empty);
			};

			lblTotalPlotsDescription.Cursor = Cursors.Hand;
			lblTotalPlotsDescription.Click += burialPlotsHandler;
			WireClickThrough(pnlReservations, reservationsHandler);
			WireClickThrough(pnlTransactions, paymentsHandler);
		}

		private void WireClickThrough(Control control, EventHandler clickHandler)
		{
			control.Cursor = Cursors.Hand;
			control.Click += clickHandler;
			foreach (Control child in control.Controls)
				WireClickThrough(child, clickHandler);
		}

		private void InitializeBurialPlotStatusNavigation()
		{
			_plotSummaryCards[0] = pnlBPTotal;
			_plotSummaryCards[1] = pnlBPAvailable;
			_plotSummaryCards[2] = pnlBPOccupied;
			_plotSummaryCards[3] = pnlBPReserved;

			Button[] filterButtons = { btnAllStatus, btnAvailableFilter, btnOccupiedFilter, btnReservedFilter };
			for (int i = 0; i < filterButtons.Length; i++)
			{
				string status = _plotStatuses[i];
				filterButtons[i].Click += (s, e) => SelectPlotStatus(status);
			}

			char[] icons = { (char)0xE7C3, (char)0xE73E, (char)0xE80F, (char)0xE823 };
			Color[] iconColors =
			{
				Color.FromArgb(110, 108, 99),
				Color.FromArgb(0, 137, 98),
				Color.FromArgb(80, 80, 76),
				Color.FromArgb(204, 82, 0)
			};
			Label[] titles = { lblBPTotalTitle, lblBPAvailableTitle, lblBPOccupiedTitle, lblBPReservedTitle };
			Label[] values = { lblBPTotalValue, lblBPAvailableValue, lblBPOccupiedValue, lblBPReservedValue };
			for (int i = 0; i < _plotSummaryCards.Length; i++)
			{
				Panel card = _plotSummaryCards[i];
				card.Cursor = Cursors.Hand;
				card.Paint += PlotSummaryCard_Paint;
				int cardIndex = i;
				WireClickThrough(card, (s, e) => SelectPlotStatus(_plotStatuses[cardIndex]));

				_plotCardIcons[i] = new Label
				{
					Anchor = AnchorStyles.Top | AnchorStyles.Right,
					BackColor = Color.Transparent,
					Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular),
					ForeColor = iconColors[i],
					Location = new Point(Math.Max(0, card.Width - 34), 10),
					Size = new Size(20, 20),
					Text = icons[i].ToString(),
					TextAlign = ContentAlignment.MiddleCenter
				};
				_plotCardIndicators[i] = new Label
				{
					Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
					AutoSize = true,
					BackColor = Color.Transparent,
					Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
					ForeColor = iconColors[i],
					Location = new Point(Math.Max(0, card.Width - 80), 60),
					Text = i == 0 ? "Active View" : "Filtered",
					Visible = false
				};
				card.Controls.Add(_plotCardIcons[i]);
				card.Controls.Add(_plotCardIndicators[i]);
				_plotCardIcons[i].Click += (s, e) => SelectPlotStatus(_plotStatuses[cardIndex]);
				_plotCardIndicators[i].Click += (s, e) => SelectPlotStatus(_plotStatuses[cardIndex]);
				values[i].ForeColor = iconColors[i];
				titles[i].Anchor |= AnchorStyles.Right;
				card.Resize += (s, e) => PositionPlotCardDecorations();
			}

			SetPlotStatusFilterCounts("0", "0", "0", "0");
			pnlBPFilters.Resize += (s, e) => PositionPlotStatusButtons();
			PositionPlotCardDecorations();
			PositionPlotStatusButtons();
			UpdatePlotSummarySelection();
		}

		private void PositionPlotStatusButtons()
		{
			Button[] buttons = { btnAllStatus, btnAvailableFilter, btnOccupiedFilter, btnReservedFilter };
			int[] widths = { 76, 110, 102, 102 };
			int gap = 6;
			int right = pnlBPFilters.ClientSize.Width - pnlBPFilters.Padding.Right - 8;
			for (int i = buttons.Length - 1; i >= 0; i--)
			{
				buttons[i].Width = widths[i];
				buttons[i].Height = 30;
				buttons[i].Top = 18;
				buttons[i].Left = right - widths[i];
				right = buttons[i].Left - gap;
			}
			lblStatusFilter.Left = Math.Max(10, buttons[0].Left);
			lblStatusFilter.Top = 2;
		}

		private void PositionPlotCardDecorations()
		{
			for (int i = 0; i < _plotSummaryCards.Length; i++)
			{
				Panel card = _plotSummaryCards[i];
				if (card == null) continue;
				_plotCardIcons[i].Left = card.ClientSize.Width - _plotCardIcons[i].Width - 10;
				_plotCardIndicators[i].Left = card.ClientSize.Width - _plotCardIndicators[i].Width - 10;
				_plotCardIndicators[i].Top = card.ClientSize.Height - _plotCardIndicators[i].Height - 8;
			}
		}

		private void SelectPlotStatus(string status)
		{
			_selectedPlotStatus = status;
			UpdatePlotSummarySelection();
			UpdatePlotStatusButtonStyles();
			FilterFirstDataGrid(pnlBurialPlotsPage, txtPlotSearch.Text.Trim());
		}

		private void UpdatePlotSummarySelection()
		{
			Color[] selectedBackColors =
			{
				Color.FromArgb(243, 246, 239),
				Color.FromArgb(239, 248, 242),
				Color.FromArgb(241, 239, 237),
				Color.FromArgb(250, 246, 236)
			};
			for (int i = 0; i < _plotSummaryCards.Length; i++)
			{
				bool isSelected = _selectedPlotStatus == _plotStatuses[i];
				_plotSummaryCards[i].BackColor = isSelected ? selectedBackColors[i] : Color.FromArgb(237, 233, 221);
				_plotCardIndicators[i].Text = i == 0 ? "Active View" : "Filtered";
				_plotCardIndicators[i].Visible = isSelected;
				_plotSummaryCards[i].Invalidate();
			}
		}

		private void PlotSummaryCard_Paint(object sender, PaintEventArgs e)
		{
			if (!(sender is Panel card)) return;
			int index = Array.IndexOf(_plotSummaryCards, card);
			if (index < 0) return;
			Color[] accents =
			{
				Color.FromArgb(0, 111, 80),
				Color.FromArgb(0, 137, 98),
				Color.FromArgb(65, 63, 60),
				Color.FromArgb(211, 91, 0)
			};
			using (Pen border = new Pen(_selectedPlotStatus == _plotStatuses[index] ? accents[index] : Color.FromArgb(225, 220, 207),
				_selectedPlotStatus == _plotStatuses[index] ? 1.5F : 1F))
			{
				e.Graphics.DrawRectangle(border, 1, 1, card.ClientSize.Width - 3, card.ClientSize.Height - 3);
			}
		}

		private void UpdatePlotStatusButtonStyles()
		{
			Button[] buttons = { btnAllStatus, btnAvailableFilter, btnOccupiedFilter, btnReservedFilter };
			Color[] activeColors =
			{
				Color.FromArgb(23, 65, 47),
				Color.FromArgb(0, 111, 80),
				Color.FromArgb(47, 45, 43),
				Color.FromArgb(174, 76, 0)
			};
			for (int i = 0; i < buttons.Length; i++)
			{
				bool selected = _selectedPlotStatus == _plotStatuses[i];
				buttons[i].UseVisualStyleBackColor = false;
				buttons[i].FlatStyle = FlatStyle.Flat;
				buttons[i].FlatAppearance.BorderSize = 0;
				buttons[i].BackColor = selected ? activeColors[i] : Color.FromArgb(237, 233, 221);
				buttons[i].ForeColor = selected ? Color.White : Color.FromArgb(30, 48, 40);
				buttons[i].Font = new Font("Segoe UI", 7.5F, selected ? FontStyle.Bold : FontStyle.Regular);
				buttons[i].FlatAppearance.MouseOverBackColor = selected ? activeColors[i] : Color.FromArgb(229, 225, 214);
			}
		}

		private void SetPlotStatusFilterCounts(string total, string available, string occupied, string reserved)
		{
			btnAllStatus.Text = "All  " + total;
			btnAvailableFilter.Text = "● Available  " + available;
			btnOccupiedFilter.Text = "● Occupied  " + occupied;
			btnReservedFilter.Text = "● Reserved  " + reserved;
			UpdatePlotStatusButtonStyles();
		}

		private void EnsureStaffPages()
		{
			if (pnlStaffDashboard != null) return;

			pnlStaffDashboard = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(246, 243, 234), Visible = false };
			pnlStaffCalendar = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(246, 243, 234), Visible = false };
			pnlStaffReservations = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(246, 243, 234), Visible = false };
			pnlStaffMaintenance = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(246, 243, 234), Visible = false };
			pnlDashboard.Controls.Add(pnlStaffDashboard);
			pnlDashboard.Controls.Add(pnlStaffCalendar);
			pnlDashboard.Controls.Add(pnlStaffReservations);
			pnlDashboard.Controls.Add(pnlStaffMaintenance);
			BuildStaffDashboard();
			BuildStaffCalendar();
			BuildStaffReservations();
			BuildStaffMaintenance();
		}

		private void BuildStaffDashboard()
		{
			Color ink = Color.FromArgb(30, 48, 40);
			Color muted = Color.FromArgb(103, 105, 97);
			Color forest = Color.FromArgb(23, 65, 47);
			TableLayoutPanel root = new TableLayoutPanel
			{
				Dock = DockStyle.Top,
				Height = 1050,
				ColumnCount = 1,
				RowCount = 4,
				Padding = new Padding(24, 20, 24, 18),
				BackColor = Color.FromArgb(246, 243, 234)
			};
			root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			root.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
			root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
			root.RowStyles.Add(new RowStyle(SizeType.Absolute, 460F));
			root.RowStyles.Add(new RowStyle(SizeType.Absolute, 340F));
			pnlStaffDashboard.Controls.Add(root);

			Panel welcome = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
			welcome.Controls.Add(new Label { Text = "STAFF OPERATIONS", Left = 0, Top = 0, AutoSize = true, ForeColor = forest, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
			lblStaffWelcome = new Label { Text = "Welcome, " + _facade.CurrentEmployeeName.Split(' ')[0], Left = 0, Top = 20, AutoSize = true, ForeColor = ink, Font = new Font("Georgia", 20F, FontStyle.Bold) };
			welcome.Controls.Add(lblStaffWelcome);
			welcome.Controls.Add(new Label { Text = "Focused daily view of active maintenance tasks and upcoming plot reservations.", Left = 0, Top = 55, AutoSize = true, ForeColor = muted, Font = new Font("Segoe UI", 9F) });
			lblStaffIdentity = new Label { Text = _facade.CurrentUserRole + "  ·  " + _facade.CurrentEmployeeNo + "  ·  Davao", AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right, ForeColor = ink, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Top = 57 };
			welcome.Controls.Add(lblStaffIdentity);
			welcome.Resize += (s, e) => lblStaffIdentity.Left = Math.Max(0, welcome.ClientSize.Width - lblStaffIdentity.Width);
			root.Controls.Add(welcome, 0, 0);

			TableLayoutPanel metrics = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Color.Transparent, Padding = new Padding(0, 4, 0, 4) };
			for (int i = 0; i < 3; i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
			int pendingMaintenance = _staffMaintenanceRows.Count(row => row.Status == "Pending");
			int inProgressMaintenance = _staffMaintenanceRows.Count(row => row.Status == "In Progress");
			int highPriorityMaintenance = _staffMaintenanceRows.Count(row => row.Priority == "High" && row.Status != "Completed");
			int upcomingReservations = _staffReservationRows.Count(row => row.ExpirationDate >= DateTime.Today && (row.Status == "Pending" || row.Status == "Confirmed"));
			metrics.Controls.Add(CreateStaffMetricCard("Active Maintenance Tasks", _staffMaintenanceRows.Count(row => row.Status == "Pending" || row.Status == "In Progress").ToString(CultureInfo.InvariantCulture), pendingMaintenance + " pending · " + inProgressMaintenance + " in progress", "⚒", "Full queue  →", (s, e) =>
			{
				SetActiveNavigationButton(btnMaintenance);
				btnMaintenance_Click(btnMaintenance, EventArgs.Empty);
			}), 0, 0);
			metrics.Controls.Add(CreateStaffMetricCard("High-Priority Work Orders", highPriorityMaintenance.ToString(CultureInfo.InvariantCulture), "High-priority tasks", "◷"), 1, 0);
			metrics.Controls.Add(CreateStaffMetricCard("Upcoming Reservations", upcomingReservations.ToString(CultureInfo.InvariantCulture), _staffReservationRows.Count(row => row.Status == "Pending") + " pending · " + _staffReservationRows.Count(row => row.Status == "Confirmed") + " confirmed", "▦", "Reservation desk  →", (s, e) =>
			{
				SetActiveNavigationButton(btnReservations);
				btnReservations_Click(btnReservations, EventArgs.Empty);
			}), 2, 0);
			root.Controls.Add(metrics, 0, 1);

			TableLayoutPanel queues = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 10) };
			queues.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
			queues.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
			queues.Controls.Add(CreateStaffMaintenanceCard(), 0, 0);
			queues.Controls.Add(CreateStaffReservationsCard(), 1, 0);
			root.Controls.Add(queues, 0, 2);

			root.Controls.Add(CreateStaffActivityCard(), 0, 3);
		}

		private Panel CreateStaffMetricCard(string title, string value, string detail, string icon, string linkText = null, EventHandler linkClick = null)
		{
			Panel card = CreateStaffCardPanel();
			card.Margin = new Padding(0, 0, 14, 0);
			card.Controls.Add(new Label { Text = title, Left = 16, Top = 14, AutoSize = true, ForeColor = Color.FromArgb(81, 83, 77), Font = new Font("Segoe UI", 8.5F) });
			card.Controls.Add(new Label { Text = icon, Left = 0, Top = 13, Width = 24, Anchor = AnchorStyles.Top | AnchorStyles.Right, ForeColor = Color.FromArgb(40, 88, 63), Font = new Font("Segoe UI Symbol", 12F), TextAlign = ContentAlignment.MiddleCenter });
			Label iconLabel = (Label)card.Controls[1];
			card.Controls.Add(new Label { Text = value, Left = 16, Top = 37, AutoSize = true, ForeColor = Color.FromArgb(31, 35, 32), Font = new Font("Georgia", 20F, FontStyle.Bold) });
			int linkWidth = string.IsNullOrEmpty(linkText) ? 0 : 112;
			Label detailLabel = new Label { Text = detail, Left = 16, Top = 76, Width = Math.Max(120, card.ClientSize.Width - 34 - linkWidth), Height = 30, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 8F) };
			card.Controls.Add(detailLabel);
			Label link = null;
			if (!string.IsNullOrEmpty(linkText))
			{
				link = new Label { Text = linkText, Left = 16, Top = 66, Width = linkWidth, Height = 30, Anchor = AnchorStyles.Top | AnchorStyles.Right, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(23, 65, 47), Font = new Font("Segoe UI", 8F, FontStyle.Bold), Cursor = Cursors.Hand };
				link.Click += linkClick;
				card.Controls.Add(link);
			}
			card.Resize += (s, e) =>
			{
				iconLabel.Left = card.ClientSize.Width - 38;
				int availableDetailWidth = card.ClientSize.Width - 34 - linkWidth;
				detailLabel.Width = Math.Max(120, availableDetailWidth);
				if (link != null) link.Left = Math.Max(16, card.ClientSize.Width - linkWidth - 16);
			};
			return card;
		}

		private Panel CreateStaffMaintenanceCard()
		{
			Panel card = CreateStaffCardPanel();
			card.Margin = new Padding(0, 0, 14, 0);
			AddStaffCardHeading(card, "Active Maintenance Tasks", "Pending and in-progress groundskeeping, stone cleaning, and repairs");
			card.Controls.Add(new Label { Text = "No maintenance data available. Connect the database to view tasks.", Left = 18, Top = 82, Width = Math.Max(200, card.ClientSize.Width - 36), Height = 44, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 8.5F) });
			Button fullQueue = new Button { Text = "Open maintenance requests  →", Left = 18, Top = 382, Width = 230, Height = 28, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(23, 65, 47), BackColor = Color.Transparent, Cursor = Cursors.Hand };
			fullQueue.FlatAppearance.BorderSize = 0;
			fullQueue.Click += (s, e) =>
			{
				if (_facade.IsPreviewMode)
					MessageBox.Show("Maintenance data is unavailable in preview mode.", "Preview Only", MessageBoxButtons.OK, MessageBoxIcon.Information);
				else
					btnMaintenance_Click(btnMaintenance, EventArgs.Empty);
			};
			card.Controls.Add(fullQueue);
			return card;
		}

		private Panel CreateStaffReservationsCard()
		{
			Panel card = CreateStaffCardPanel();
			card.Margin = new Padding(0);
			AddStaffCardHeading(card, "Upcoming Reservations", "Soonest active holds and confirmed sanctuary bookings");
			card.Controls.Add(new Label { Text = "No reservation data available. Connect the database to view bookings.", Left = 18, Top = 82, Width = Math.Max(200, card.ClientSize.Width - 36), Height = 44, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 8.5F) });
			return card;
		}

		private Panel CreateStaffActivityCard()
		{
			Panel card = CreateStaffCardPanel();
			card.Margin = new Padding(0, 8, 0, 0);
			AddStaffCardHeading(card, "Activity Log", "Recent maintenance updates and reservation confirmations recorded by sanctuary staff");
			card.Controls.Add(new Label { Text = "No activity data available. Connect the database to view staff activity.", Left = 18, Top = 76, AutoSize = true, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 8.5F) });
			return card;
		}

		private Panel CreateStaffCardPanel()
		{
			return new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(239, 236, 228), Padding = new Padding(0), BorderStyle = BorderStyle.FixedSingle };
		}

		private void AddStaffCardHeading(Panel card, string title, string subtitle)
		{
			card.Controls.Add(new Label { Text = title, Left = 18, Top = 14, AutoSize = true, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Georgia", 14F, FontStyle.Bold) });
			card.Controls.Add(new Label { Text = subtitle, Left = 18, Top = 39, Width = Math.Max(120, card.Width - 36), Height = 28, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 8F) });
		}

		private void AddStaffQueueEntry(Panel card, int top, string title, string description, string meta, string status)
		{
			Label titleLabel = new Label { Text = title, Left = 18, Top = top, Width = Math.Max(120, card.ClientSize.Width - 220), Height = 20, Anchor = AnchorStyles.Top | AnchorStyles.Left, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Segoe UI", 8F, FontStyle.Bold) };
			Label statusLabel = new Label { Text = status, Left = Math.Max(18, card.ClientSize.Width - 190), Top = top, Width = 170, Height = 20, Anchor = AnchorStyles.Top | AnchorStyles.Right, TextAlign = ContentAlignment.TopRight, ForeColor = status.StartsWith("High", StringComparison.Ordinal) ? Color.FromArgb(173, 25, 55) : Color.FromArgb(23, 65, 47), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) };
			card.Controls.Add(titleLabel);
			card.Controls.Add(statusLabel);
			card.Resize += (s, e) =>
			{
				titleLabel.Width = Math.Max(120, card.ClientSize.Width - 220);
				statusLabel.Left = Math.Max(18, card.ClientSize.Width - 190);
			};
			card.Controls.Add(new Label { Text = description, Left = 18, Top = top + 23, Width = Math.Max(200, card.Width - 36), Height = 34, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.FromArgb(55, 53, 49), Font = new Font("Segoe UI", 8.5F) });
			card.Controls.Add(new Label { Text = meta, Left = 18, Top = top + 60, Width = Math.Max(200, card.Width - 36), Height = 24, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 7.5F) });
		}

		private void AddStaffReservationEntry(Panel card, int top, string code, string name, string location, string note, string status, string holdDate)
		{
			card.Controls.Add(new Label { Text = code, Left = 18, Top = top, AutoSize = true, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
			card.Controls.Add(new Label { Text = status, Left = 18, Top = top, Width = Math.Max(100, card.Width - 36), Height = 18, Anchor = AnchorStyles.Top | AnchorStyles.Right, TextAlign = ContentAlignment.TopRight, ForeColor = status == "Pending" ? Color.FromArgb(174, 76, 0) : Color.FromArgb(0, 111, 80), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
			card.Controls.Add(new Label { Text = name, Left = 18, Top = top + 20, AutoSize = true, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
			card.Controls.Add(new Label { Text = location, Left = 18, Top = top + 40, Width = Math.Max(170, card.Width - 36), Height = 18, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 7.5F) });
			card.Controls.Add(new Label { Text = note + "  ·  Hold until " + holdDate, Left = 18, Top = top + 58, Width = Math.Max(170, card.Width - 36), Height = 24, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.FromArgb(83, 85, 79), Font = new Font("Segoe UI", 7.5F) });
		}

		private sealed class StaffMaintenanceRow
		{
			public string Id { get; set; }
			public string Plot { get; set; }
			public string Location { get; set; }
			public string Type { get; set; }
			public string Description { get; set; }
			public string Priority { get; set; }
			public string AssignedStaff { get; set; }
			public string Status { get; set; }
		}

		private void BuildStaffMaintenance()
		{
			pnlStaffMaintenance.Padding = new Padding(24, 18, 24, 20);
			pnlStaffMaintenance.Controls.Clear();
			TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Top, Height = 820, ColumnCount = 1, RowCount = 3, BackColor = Color.FromArgb(246, 243, 234), Margin = Padding.Empty };
			root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			root.RowStyles.Add(new RowStyle(SizeType.Absolute, 135F));
			root.RowStyles.Add(new RowStyle(SizeType.Absolute, 165F));
			root.RowStyles.Add(new RowStyle(SizeType.Absolute, 520F));
			pnlStaffMaintenance.Controls.Add(root);

			Panel header = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
			header.Controls.Add(new Label { Text = "—  O P E R A T I O N S   &   G R O U N D S K E E P I N G", Left = 0, Top = 8, AutoSize = true, ForeColor = Color.FromArgb(50, 105, 82), Font = new Font("Segoe UI", 8F, FontStyle.Bold) });
			header.Controls.Add(new Label { Text = "Maintenance Requests", Left = 0, Top = 27, AutoSize = true, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Georgia", 30F, FontStyle.Bold) });
			header.Controls.Add(new Label { Text = "Track groundskeeping, monument repairs, memorial stone cleaning, and staff task allocations.", Left = 0, Top = 83, AutoSize = true, ForeColor = Color.FromArgb(100, 120, 110), Font = new Font("Segoe UI", 9F) });
			Button createRequest = new Button { Text = "＋  Create Request", Width = 180, Height = 42, Top = 48, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(23, 65, 47), ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
			createRequest.FlatAppearance.BorderSize = 0;
			createRequest.Click += (s, e) => btnCreateMaintenanceRequest_Click(btnCreateMaintenanceRequest, EventArgs.Empty);
			header.Controls.Add(createRequest);
			header.Resize += (s, e) => createRequest.Left = Math.Max(0, header.ClientSize.Width - createRequest.Width);
			root.Controls.Add(header, 0, 0);

			TableLayoutPanel metrics = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Color.Transparent, Padding = new Padding(0, 8, 0, 8) };
			for (int i = 0; i < 4; i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
			metrics.Controls.Add(CreateReservationMetricCard("TOTAL REQUESTS", _staffMaintenanceRows.Count.ToString(CultureInfo.InvariantCulture), "Work orders logged", Color.FromArgb(30, 48, 40)), 0, 0);
			metrics.Controls.Add(CreateReservationMetricCard("PENDING ORDERS", _staffMaintenanceRows.Count(row => row.Status == "Pending").ToString(CultureInfo.InvariantCulture), "Awaiting dispatch", Color.FromArgb(164, 81, 11)), 1, 0);
			metrics.Controls.Add(CreateReservationMetricCard("IN PROGRESS", _staffMaintenanceRows.Count(row => row.Status == "In Progress").ToString(CultureInfo.InvariantCulture), "Ground crews active", Color.FromArgb(30, 72, 173)), 2, 0);
			metrics.Controls.Add(CreateReservationMetricCard("COMPLETED", _staffMaintenanceRows.Count(row => row.Status == "Completed").ToString(CultureInfo.InvariantCulture), "Inspected & cleared", Color.FromArgb(0, 105, 77)), 3, 0);
			root.Controls.Add(metrics, 0, 1);

			Panel registry = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(239, 236, 228), Padding = new Padding(16), Margin = new Padding(0, 8, 0, 0), BorderStyle = BorderStyle.FixedSingle };
			root.Controls.Add(registry, 0, 2);
			_staffMaintenanceSearchBox = new TextBox { Left = 4, Top = 5, Width = 340, Height = 30, Font = new Font("Segoe UI", 8F) };
			_staffMaintenanceSearchBox.TextChanged += (s, e) => RefreshStaffMaintenance();
			registry.Controls.Add(_staffMaintenanceSearchBox);
			Label searchHint = new Label { Text = "⌕  Search request ID, plot, staff, or task...", Left = 12, Top = 9, Width = 320, Height = 22, ForeColor = Color.FromArgb(130, 130, 122), BackColor = Color.FromArgb(250, 248, 244), Font = new Font("Segoe UI", 7.5F), Cursor = Cursors.IBeam };
			searchHint.Click += (s, e) => _staffMaintenanceSearchBox.Focus();
			registry.Controls.Add(searchHint);
			_staffMaintenanceSearchBox.TextChanged += (s, e) => searchHint.Visible = _staffMaintenanceSearchBox.TextLength == 0;

			_staffMaintenanceTypeFilter = CreateMaintenanceFilter(new[] { "All Request Types", "Landscaping", "Stone Cleaning", "Marker Repair", "Grave Digging", "General Grounds" }, 150);
			_staffMaintenancePriorityFilter = CreateMaintenanceFilter(new[] { "All Priorities", "High", "Medium", "Low" }, 135);
			_staffMaintenanceStatusFilter = CreateMaintenanceFilter(new[] { "All Statuses", "Pending", "In Progress", "Completed" }, 135);
			_staffMaintenanceTypeFilter.SelectedIndexChanged += (s, e) => RefreshStaffMaintenance();
			_staffMaintenancePriorityFilter.SelectedIndexChanged += (s, e) => RefreshStaffMaintenance();
			_staffMaintenanceStatusFilter.SelectedIndexChanged += (s, e) => RefreshStaffMaintenance();
			registry.Controls.Add(_staffMaintenanceTypeFilter);
			registry.Controls.Add(_staffMaintenancePriorityFilter);
			registry.Controls.Add(_staffMaintenanceStatusFilter);

			TableLayoutPanel headers = CreateMaintenanceTableRow();
			headers.Left = 4;
			headers.Top = 46;
			headers.Height = 34;
			headers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			string[] titles = { "Request ID", "Plot Location", "Type", "Description", "Priority", "Assigned Staff", "Status", "Quick Actions" };
			for (int i = 0; i < titles.Length; i++) headers.Controls.Add(new Label { Text = titles[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(5, 0, 3, 0), ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) }, i, 0);
			registry.Controls.Add(headers);
			FlowLayoutPanel rows = new FlowLayoutPanel { Name = "staffMaintenanceRows", Left = 4, Top = 82, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Color.Transparent, Margin = Padding.Empty };
			registry.Controls.Add(rows);
			rows.Resize += (s, e) => { foreach (TableLayoutPanel row in rows.Controls.OfType<TableLayoutPanel>()) row.Width = Math.Max(700, rows.ClientSize.Width - 18); };
			registry.Resize += (s, e) =>
			{
				int right = registry.ClientSize.Width - 4;
				_staffMaintenanceStatusFilter.Left = right - _staffMaintenanceStatusFilter.Width;
				_staffMaintenancePriorityFilter.Left = _staffMaintenanceStatusFilter.Left - _staffMaintenancePriorityFilter.Width - 8;
				_staffMaintenanceTypeFilter.Left = _staffMaintenancePriorityFilter.Left - _staffMaintenanceTypeFilter.Width - 8;
				_staffMaintenanceSearchBox.Width = Math.Max(180, Math.Min(340, _staffMaintenanceTypeFilter.Left - 16));
				searchHint.Width = Math.Max(160, _staffMaintenanceSearchBox.Width - 20);
				headers.Width = Math.Max(700, registry.ClientSize.Width - 8);
				rows.Top = headers.Bottom + 2;
				rows.Width = Math.Max(700, registry.ClientSize.Width - 8);
				rows.Height = Math.Max(100, registry.ClientSize.Height - rows.Top - 4);
			};
			RefreshStaffMaintenance();
		}

		private ComboBox CreateMaintenanceFilter(string[] items, int width)
		{
			ComboBox filter = new ComboBox { Width = width, Height = 28, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 8F), Anchor = AnchorStyles.Top | AnchorStyles.Right };
			filter.Items.AddRange(items.Cast<object>().ToArray());
			filter.SelectedIndex = 0;
			return filter;
		}

		private TableLayoutPanel CreateMaintenanceTableRow()
		{
			TableLayoutPanel row = new TableLayoutPanel { ColumnCount = 8, RowCount = 1, BackColor = Color.Transparent, Margin = Padding.Empty, Padding = new Padding(2, 0, 2, 0) };
			float[] widths = { 10F, 15F, 9F, 22F, 7F, 14F, 9F, 14F };
			foreach (float width in widths) row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
			row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			return row;
		}

		private void RefreshStaffMaintenance()
		{
			if (_staffMaintenanceSearchBox == null || _staffMaintenanceTypeFilter == null || pnlStaffMaintenance == null) return;
			Control rowsControl = pnlStaffMaintenance.Controls.Find("staffMaintenanceRows", true).FirstOrDefault();
			if (!(rowsControl is FlowLayoutPanel rows)) return;
			rows.SuspendLayout();
			foreach (Control oldRow in rows.Controls.Cast<Control>().ToList()) { rows.Controls.Remove(oldRow); oldRow.Dispose(); }
			string query = _staffMaintenanceSearchBox.Text.Trim();
			string type = _staffMaintenanceTypeFilter.SelectedItem as string;
			string priority = _staffMaintenancePriorityFilter.SelectedItem as string;
			string status = _staffMaintenanceStatusFilter.SelectedItem as string;
			IEnumerable<StaffMaintenanceRow> filtered = _staffMaintenanceRows;
			if (!string.IsNullOrEmpty(query)) filtered = filtered.Where(row => (row.Id + " " + row.Plot + " " + row.Location + " " + row.Type + " " + row.Description + " " + row.AssignedStaff).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
			if (!string.IsNullOrEmpty(type) && type != "All Request Types") filtered = filtered.Where(row => row.Type == type);
			if (!string.IsNullOrEmpty(priority) && priority != "All Priorities") filtered = filtered.Where(row => row.Priority == priority);
			if (!string.IsNullOrEmpty(status) && status != "All Statuses") filtered = filtered.Where(row => row.Status == status);
			foreach (StaffMaintenanceRow request in filtered)
			{
				TableLayoutPanel row = CreateMaintenanceTableRow();
				row.Height = 64;
				row.Width = Math.Max(700, rows.ClientSize.Width - 18);
				row.Paint += (s, e) => { using (Pen pen = new Pen(Color.FromArgb(226, 222, 214))) e.Graphics.DrawLine(pen, 0, row.ClientSize.Height - 1, row.ClientSize.Width, row.ClientSize.Height - 1); };
				row.Controls.Add(new Label { Text = request.Id, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(5, 0, 4, 0), AutoEllipsis = true, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Segoe UI", 7F, FontStyle.Bold) }, 0, 0);
				Panel location = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 0, 4, 0) };
				Label plotCode = new Label { Text = request.Plot, Left = 0, Top = 11, Width = Math.Max(20, location.ClientSize.Width), Height = 18, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AutoEllipsis = true, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) };
				Label plotLocation = new Label { Text = request.Location, Left = 0, Top = 29, Width = Math.Max(20, location.ClientSize.Width), Height = 28, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AutoEllipsis = true, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 6.5F) };
				location.Controls.Add(plotCode);
				location.Controls.Add(plotLocation);
				location.Resize += (s, e) => { plotCode.Width = location.ClientSize.Width; plotLocation.Width = location.ClientSize.Width; };
				row.Controls.Add(location, 1, 0);
				row.Controls.Add(new Label { Text = request.Type, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(5, 0, 4, 0), AutoEllipsis = true, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) }, 2, 0);
				row.Controls.Add(new Label { Text = request.Description, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(5, 0, 4, 0), ForeColor = Color.FromArgb(70, 72, 68), Font = new Font("Segoe UI", 7.5F) }, 3, 0);
				row.Controls.Add(CreateMaintenanceBadge(request.Priority), 4, 0);
				row.Controls.Add(new Label { Text = request.AssignedStaff, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(5, 0, 4, 0), AutoEllipsis = true, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Segoe UI", 7F) }, 5, 0);
				row.Controls.Add(CreateMaintenanceBadge(request.Status), 6, 0);
				Panel actions = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = Padding.Empty };
				FlowLayoutPanel actionButtons = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty };
				actions.Controls.Add(actionButtons);
				actions.Resize += (s, e) =>
				{
					actionButtons.Left = Math.Max(0, (actions.ClientSize.Width - actionButtons.Width) / 2);
					actionButtons.Top = Math.Max(0, (actions.ClientSize.Height - actionButtons.Height) / 2);
				};
				if (request.Status == "In Progress" || request.Status == "Pending")
				{
					string actionText = request.Status == "Pending" ? "Dispatch" : "✓ Complete";
					Button action = new Button { Text = actionText, Width = request.Status == "Pending" ? 68 : 78, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = request.Status == "Pending" ? Color.FromArgb(24, 73, 240) : Color.FromArgb(0, 111, 80), ForeColor = Color.White, Font = new Font("Segoe UI", 7F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 5, 0) };
					action.FlatAppearance.BorderSize = 0;
					action.Click += (s, e) => ShowMaintenancePreviewNotice();
					actionButtons.Controls.Add(action);
				}
				Button view = new Button { Text = "View", Width = 44, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(250, 248, 244), ForeColor = Color.FromArgb(74, 74, 70), Font = new Font("Segoe UI", 7F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = Padding.Empty };
				view.FlatAppearance.BorderColor = Color.FromArgb(210, 206, 198);
				view.FlatAppearance.BorderSize = 1;
				view.Click += (s, e) => MessageBox.Show(request.Id + "\n" + request.Plot + " · " + request.Location + "\n" + request.Type + " — " + request.Priority + " priority\n" + request.Description + "\nAssigned to: " + request.AssignedStaff + "\nStatus: " + request.Status, "Maintenance Request — Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
				actionButtons.Controls.Add(view);
				row.Controls.Add(actions, 7, 0);
				rows.Controls.Add(row);
			}
			if (rows.Controls.Count == 0)
				rows.Controls.Add(new Label { Text = "No maintenance data available. Connect the database to load requests.", AutoSize = true, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 8F), Margin = new Padding(8, 18, 0, 0) });
			rows.ResumeLayout();
		}

		private Control CreateMaintenanceBadge(string text)
		{
			Color backColor = text == "High" ? Color.FromArgb(255, 222, 232) : text == "Medium" ? Color.FromArgb(255, 242, 190) : text == "Low" ? Color.FromArgb(205, 246, 228) : text == "Pending" ? Color.FromArgb(255, 242, 190) : text == "Completed" ? Color.FromArgb(205, 246, 228) : Color.FromArgb(220, 232, 255);
			Color foreColor = text == "High" ? Color.FromArgb(165, 0, 61) : text == "Medium" || text == "Pending" ? Color.FromArgb(150, 85, 0) : text == "Low" || text == "Completed" ? Color.FromArgb(0, 105, 77) : Color.FromArgb(30, 60, 150);
			return new Label { Text = "●  " + text, AutoSize = true, BackColor = backColor, ForeColor = foreColor, Font = new Font("Segoe UI", 6.5F, FontStyle.Bold), Padding = new Padding(5, 4, 5, 4), Margin = new Padding(0, 19, 0, 0) };
		}

		private void ShowMaintenancePreviewNotice()
		{
			MessageBox.Show("Maintenance actions are disabled in preview mode. Connect the database to save changes.", "Preview Only", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private sealed class StaffReservationRow
		{
			public string Id { get; set; }
			public string Applicant { get; set; }
			public string Phone { get; set; }
			public string Plot { get; set; }
			public string Section { get; set; }
			public DateTime ReservedOn { get; set; }
			public DateTime ExpirationDate { get; set; }
			public string Status { get; set; }
		}

		private void BuildStaffReservations()
		{
			pnlStaffReservations.Padding = new Padding(24, 18, 24, 20);
			pnlStaffReservations.Controls.Clear();
			TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Top, Height = 850, ColumnCount = 1, RowCount = 3, BackColor = Color.FromArgb(246, 243, 234), Margin = Padding.Empty };
			root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			root.RowStyles.Add(new RowStyle(SizeType.Absolute, 135F));
			root.RowStyles.Add(new RowStyle(SizeType.Absolute, 165F));
			root.RowStyles.Add(new RowStyle(SizeType.Absolute, 550F));
			pnlStaffReservations.Controls.Add(root);

			Panel header = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
			header.Controls.Add(new Label { Text = "—  B O O K I N G   &   H O L D   D E S K", Left = 0, Top = 8, AutoSize = true, ForeColor = Color.FromArgb(50, 105, 82), Font = new Font("Segoe UI", 8F, FontStyle.Bold) });
			header.Controls.Add(new Label { Text = "Reservations", Left = 0, Top = 27, AutoSize = true, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Georgia", 32F, FontStyle.Bold) });
			header.Controls.Add(new Label { Text = "Monitor plot reservations, track expiration dates, verify holding deposits, and confirm deeds.", Left = 0, Top = 83, AutoSize = true, ForeColor = Color.FromArgb(100, 120, 110), Font = new Font("Segoe UI", 9F) });
			Button addReservation = new Button { Text = "＋  Add Reservation", Width = 180, Height = 42, Top = 48, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(23, 65, 47), ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
			addReservation.FlatAppearance.BorderSize = 0;
			addReservation.Click += (s, e) => btnAddReservation_Click(btnAddReservation, EventArgs.Empty);
			header.Controls.Add(addReservation);
			header.Resize += (s, e) => addReservation.Left = Math.Max(0, header.ClientSize.Width - addReservation.Width);
			root.Controls.Add(header, 0, 0);

			TableLayoutPanel metrics = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Color.Transparent, Padding = new Padding(0, 8, 0, 8) };
			for (int i = 0; i < 4; i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
			metrics.Controls.Add(CreateReservationMetricCard("TOTAL BOOKINGS", _staffReservationRows.Count.ToString(CultureInfo.InvariantCulture), "Active, pending & completed", Color.FromArgb(30, 48, 40)), 0, 0);
			metrics.Controls.Add(CreateReservationMetricCard("PENDING CONFIRMATION", _staffReservationRows.Count(row => row.Status == "Pending").ToString(CultureInfo.InvariantCulture), "Awaiting balance or docs", Color.FromArgb(164, 81, 11)), 1, 0);
			metrics.Controls.Add(CreateReservationMetricCard("CONFIRMED DEEDS", _staffReservationRows.Count(row => row.Status == "Confirmed").ToString(CultureInfo.InvariantCulture), "Payment verified & locked", Color.FromArgb(0, 105, 77)), 2, 0);
			metrics.Controls.Add(CreateReservationMetricCard("CANCELLED / EXPIRED", _staffReservationRows.Count(row => row.Status == "Cancelled" || row.Status == "Expired").ToString(CultureInfo.InvariantCulture), "Released back to inventory", Color.FromArgb(165, 0, 61)), 3, 0);
			root.Controls.Add(metrics, 0, 1);

			Panel registry = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(239, 236, 228), Padding = new Padding(16), Margin = new Padding(0, 8, 0, 0), BorderStyle = BorderStyle.FixedSingle };
			root.Controls.Add(registry, 0, 2);
			_staffReservationSearchBox = new TextBox { Left = 4, Top = 4, Width = 340, Height = 30, Font = new Font("Segoe UI", 8F) };
			_staffReservationSearchBox.TextChanged += (s, e) => RefreshStaffReservations();
			registry.Controls.Add(_staffReservationSearchBox);
			Label searchHint = new Label { Text = "⌕  Search applicant name, plot ID, phone...", Left = 12, Top = 8, Width = 320, Height = 22, ForeColor = Color.FromArgb(130, 130, 122), BackColor = Color.FromArgb(250, 248, 244), Font = new Font("Segoe UI", 7.5F), Cursor = Cursors.IBeam };
			searchHint.Click += (s, e) => _staffReservationSearchBox.Focus();
			registry.Controls.Add(searchHint);
			_staffReservationSearchBox.TextChanged += (s, e) => searchHint.Visible = _staffReservationSearchBox.TextLength == 0;
			_staffReservationStatusFilter = new ComboBox { Width = 150, Height = 28, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 8F), Anchor = AnchorStyles.Top | AnchorStyles.Right };
			_staffReservationStatusFilter.Items.AddRange(new object[] { "All Statuses", "Pending", "Confirmed", "Cancelled", "Expired" });
			_staffReservationStatusFilter.SelectedIndex = 0;
			_staffReservationStatusFilter.SelectedIndexChanged += (s, e) => RefreshStaffReservations();
			registry.Controls.Add(_staffReservationStatusFilter);
			TableLayoutPanel columnHeaders = CreateReservationTableRow();
			columnHeaders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			columnHeaders.Height = 34;
			columnHeaders.Left = 4;
			columnHeaders.Top = 46;
			string[] titles = { "Reservation ID", "Applicant Name", "Plot ID & Section", "Reserved On", "Expiration Date", "Status", "Actions" };
			for (int i = 0; i < titles.Length; i++) columnHeaders.Controls.Add(new Label { Text = titles[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 7F, FontStyle.Bold) }, i, 0);
			registry.Controls.Add(columnHeaders);
			FlowLayoutPanel rows = new FlowLayoutPanel { Name = "staffReservationRows", Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Color.Transparent, Margin = Padding.Empty, Left = 4, Top = 82 };
			registry.Controls.Add(rows);
			rows.Resize += (s, e) =>
			{
				foreach (TableLayoutPanel row in rows.Controls.OfType<TableLayoutPanel>()) row.Width = Math.Max(700, rows.ClientSize.Width - 18);
			};
			registry.Resize += (s, e) =>
			{
				_staffReservationStatusFilter.Left = registry.ClientSize.Width - _staffReservationStatusFilter.Width - 4;
				_staffReservationSearchBox.Width = Math.Max(180, Math.Min(340, _staffReservationStatusFilter.Left - 16));
				searchHint.Width = Math.Max(160, _staffReservationSearchBox.Width - 20);
				columnHeaders.Width = Math.Max(700, registry.ClientSize.Width - 8);
				rows.Left = 4;
				rows.Top = columnHeaders.Bottom + 2;
				rows.Width = Math.Max(700, registry.ClientSize.Width - 8);
				rows.Height = Math.Max(100, registry.ClientSize.Height - rows.Top - 4);
			};
			RefreshStaffReservations();
		}


		private Panel CreateReservationMetricCard(string title, string value, string detail, Color valueColor)
		{
			Panel card = CreateStaffCardPanel();
			card.Margin = new Padding(0, 0, 12, 0);
			card.Controls.Add(new Label { Text = title, Left = 14, Top = 16, AutoSize = true, ForeColor = Color.FromArgb(67, 78, 70), Font = new Font("Segoe UI", 8F) });
			card.Controls.Add(new Label { Text = value, Left = 14, Top = 48, AutoSize = true, ForeColor = valueColor, Font = new Font("Georgia", 24F, FontStyle.Bold) });
			card.Controls.Add(new Label { Text = detail, Left = 14, Top = 102, Width = 220, Height = 24, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.FromArgb(116, 139, 124), Font = new Font("Segoe UI", 7.5F) });
			return card;
		}

		private TableLayoutPanel CreateReservationTableRow()
		{
			TableLayoutPanel row = new TableLayoutPanel { ColumnCount = 7, RowCount = 1, BackColor = Color.Transparent, Margin = Padding.Empty, Padding = new Padding(2, 0, 2, 0) };
			float[] widths = { 12F, 16F, 17F, 11F, 12F, 11F, 21F };
			foreach (float width in widths) row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
			row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			return row;
		}

		private void RefreshStaffReservations()
		{
			if (_staffReservationSearchBox == null || _staffReservationStatusFilter == null || pnlStaffReservations == null) return;
			Control rowsControl = pnlStaffReservations.Controls.Find("staffReservationRows", true).FirstOrDefault();
			if (!(rowsControl is FlowLayoutPanel rows)) return;
			rows.SuspendLayout();
			foreach (Control oldRow in rows.Controls.Cast<Control>().ToList())
			{
				rows.Controls.Remove(oldRow);
				oldRow.Dispose();
			}
			string query = _staffReservationSearchBox.Text.Trim();
			string status = _staffReservationStatusFilter.SelectedItem as string;
			IEnumerable<StaffReservationRow> filtered = _staffReservationRows;
			if (!string.IsNullOrEmpty(query))
				filtered = filtered.Where(row => (row.Id + " " + row.Applicant + " " + row.Phone + " " + row.Plot + " " + row.Section).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
			if (!string.IsNullOrEmpty(status) && status != "All Statuses")
				filtered = filtered.Where(row => row.Status == status);
			foreach (StaffReservationRow reservation in filtered)
			{
				TableLayoutPanel row = CreateReservationTableRow();
				row.Height = 54;
				row.Width = Math.Max(700, rows.ClientSize.Width - 18);
				row.Paint += (s, e) =>
				{
					using (Pen pen = new Pen(Color.FromArgb(226, 222, 214)))
						e.Graphics.DrawLine(pen, 0, row.ClientSize.Height - 1, row.ClientSize.Width, row.ClientSize.Height - 1);
				};
				row.Controls.Add(new Label { Text = reservation.Id, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Segoe UI", 7F, FontStyle.Bold) }, 0, 0);
				Panel applicantCell = new Panel { Dock = DockStyle.Fill };
				applicantCell.Controls.Add(new Label { Text = reservation.Applicant, Left = 0, Top = 11, AutoSize = true, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Segoe UI", 7.5F) });
				applicantCell.Controls.Add(new Label { Text = reservation.Phone, Left = 0, Top = 27, AutoSize = true, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 6.5F) });
				row.Controls.Add(applicantCell, 1, 0);
				Panel plotCell = new Panel { Dock = DockStyle.Fill };
				plotCell.Controls.Add(new Label { Text = reservation.Plot, Left = 0, Top = 7, AutoSize = true, ForeColor = Color.FromArgb(0, 105, 77), Font = new Font("Segoe UI", 7F, FontStyle.Bold) });
				plotCell.Controls.Add(new Label { Text = reservation.Section, Left = 0, Top = 26, AutoSize = true, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 6.5F) });
				row.Controls.Add(plotCell, 2, 0);
				row.Controls.Add(new Label { Text = reservation.ReservedOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 7F) }, 3, 0);
				row.Controls.Add(new Label { Text = reservation.ExpirationDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(55, 53, 49), Font = new Font("Segoe UI", 7F) }, 4, 0);
				row.Controls.Add(CreateReservationStatusBadge(reservation.Status), 5, 0);
				FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.Transparent, Padding = Padding.Empty, Margin = Padding.Empty };
				Button view = new Button { Text = "◉", Width = 28, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = Color.Transparent, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI Symbol", 9F), Cursor = Cursors.Hand, Margin = new Padding(0, 12, 3, 0) };
				view.FlatAppearance.BorderSize = 0;
				view.Click += (s, e) => MessageBox.Show(reservation.Id + "\n" + reservation.Applicant + " · " + reservation.Phone + "\n" + reservation.Plot + " · " + reservation.Section + "\nReserved: " + reservation.ReservedOn.ToString("yyyy-MM-dd") + "\nExpires: " + reservation.ExpirationDate.ToString("yyyy-MM-dd") + "\nStatus: " + reservation.Status, "Reservation Details — Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
				actions.Controls.Add(view);
				if (reservation.Status == "Pending")
				{
					Button confirm = new Button { Text = "✓ Confirm", Width = 66, Height = 26, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 111, 80), ForeColor = Color.White, Font = new Font("Segoe UI", 6.5F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(2, 12, 2, 0) };
					Button cancel = new Button { Text = "⊘ Cancel", Width = 60, Height = 26, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(190, 0, 57), ForeColor = Color.White, Font = new Font("Segoe UI", 6.5F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(2, 12, 0, 0) };
					confirm.FlatAppearance.BorderSize = 0;
					cancel.FlatAppearance.BorderSize = 0;
					confirm.Click += (s, e) => ShowReservationPreviewNotice();
					cancel.Click += (s, e) => ShowReservationPreviewNotice();
					actions.Controls.Add(confirm);
					actions.Controls.Add(cancel);
				}
				row.Controls.Add(actions, 6, 0);
				rows.Controls.Add(row);
			}
			if (rows.Controls.Count == 0)
				rows.Controls.Add(new Label { Text = "No reservation data available. Connect the database to load bookings.", AutoSize = true, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 8F), Margin = new Padding(8, 18, 0, 0) });
			rows.ResumeLayout();
		}

		private Control CreateReservationStatusBadge(string status)
		{
			Color backColor = status == "Pending" ? Color.FromArgb(255, 242, 190) : status == "Confirmed" ? Color.FromArgb(205, 246, 228) : Color.FromArgb(255, 222, 232);
			Color foreColor = status == "Pending" ? Color.FromArgb(150, 85, 0) : status == "Confirmed" ? Color.FromArgb(0, 105, 77) : Color.FromArgb(165, 0, 61);
			Label badge = new Label { Text = "●  " + status, AutoSize = true, BackColor = backColor, ForeColor = foreColor, Font = new Font("Segoe UI", 6.5F, FontStyle.Bold), Padding = new Padding(6, 4, 6, 4), Margin = new Padding(0, 15, 0, 0) };
			return badge;
		}

		private void ShowReservationPreviewNotice()
		{
			MessageBox.Show("Reservation actions are disabled in preview mode. Connect the database to save changes.", "Preview Only", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private sealed class StaffCalendarEvent
		{
			public DateTime Date { get; set; }
			public string Code { get; set; }
			public string Type { get; set; }
			public string Title { get; set; }
			public string Plot { get; set; }
			public string Location { get; set; }
			public string AssignedTo { get; set; }
			public string Status { get; set; }
			public bool IsHighPriority { get; set; }
		}

		private void BuildStaffCalendar()
		{
			Color ink = Color.FromArgb(30, 48, 40);
			Color muted = Color.FromArgb(103, 105, 97);
			Color forest = Color.FromArgb(23, 65, 47);
			pnlStaffCalendar.Padding = new Padding(18, 10, 18, 14);
			pnlStaffCalendar.Controls.Clear();

			TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.FromArgb(246, 243, 234), Margin = Padding.Empty };
			layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
			layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
			layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			pnlStaffCalendar.Controls.Add(layout);

			Panel header = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
			header.Controls.Add(new Label { Text = "W O R K F L O W   P L A N N I N G", Left = 0, Top = 0, AutoSize = true, ForeColor = forest, Font = new Font("Segoe UI", 8F, FontStyle.Bold) });
			header.Controls.Add(new Label { Text = "Calendar", Left = 0, Top = 16, AutoSize = true, ForeColor = ink, Font = new Font("Georgia", 24F, FontStyle.Bold) });
			header.Controls.Add(new Label { Text = "Monthly schedule of maintenance work orders and plot reservation milestones.", Left = 0, Top = 54, AutoSize = true, ForeColor = muted, Font = new Font("Segoe UI", 8.5F) });
			Button scheduleMaintenance = CreateCalendarActionButton("＋  Schedule Maintenance", false);
			Button newReservation = CreateCalendarActionButton("▦  New Reservation", true);
			header.Controls.Add(scheduleMaintenance);
			header.Controls.Add(newReservation);
			header.Resize += (s, e) =>
			{
				newReservation.Left = Math.Max(0, header.ClientSize.Width - newReservation.Width);
				scheduleMaintenance.Left = Math.Max(0, newReservation.Left - scheduleMaintenance.Width - 10);
			};
			scheduleMaintenance.Click += (s, e) => btnCreateMaintenanceRequest_Click(btnCreateMaintenanceRequest, EventArgs.Empty);
			newReservation.Click += (s, e) => btnAddReservation_Click(btnAddReservation, EventArgs.Empty);
			layout.Controls.Add(header, 0, 0);

			Panel toolbar = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
			Button previousMonth = new Button { Text = "‹", Left = 0, Top = 7, Width = 32, Height = 34, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(239, 236, 228), ForeColor = ink, Font = new Font("Segoe UI", 13F), Cursor = Cursors.Hand };
			Button nextMonth = new Button { Text = "›", Left = 196, Top = 7, Width = 32, Height = 34, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(239, 236, 228), ForeColor = ink, Font = new Font("Segoe UI", 13F), Cursor = Cursors.Hand };
			previousMonth.FlatAppearance.BorderColor = Color.FromArgb(226, 222, 214);
			nextMonth.FlatAppearance.BorderColor = Color.FromArgb(226, 222, 214);
			_staffCalendarMonthLabel = new Label { Left = 32, Top = 7, Width = 164, Height = 34, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(239, 236, 228), ForeColor = ink, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
			_staffCalendarEventCountLabel = new Label { Left = 236, Top = 7, Width = 155, Height = 34, TextAlign = ContentAlignment.MiddleLeft, ForeColor = forest, Font = new Font("Segoe UI", 8F) };
			previousMonth.Click += (s, e) => ChangeStaffCalendarMonth(-1);
			nextMonth.Click += (s, e) => ChangeStaffCalendarMonth(1);
			toolbar.Controls.Add(previousMonth);
			toolbar.Controls.Add(_staffCalendarMonthLabel);
			toolbar.Controls.Add(nextMonth);
			toolbar.Controls.Add(_staffCalendarEventCountLabel);
			_staffCalendarActiveCheckBox = new CheckBox { Text = "Active only", AutoSize = true, Top = 15, ForeColor = ink, Font = new Font("Segoe UI", 8F) };
			_staffCalendarActiveCheckBox.CheckedChanged += (s, e) => { _staffCalendarActiveOnly = _staffCalendarActiveCheckBox.Checked; RefreshStaffCalendar(); };
			toolbar.Controls.Add(_staffCalendarActiveCheckBox);
			_staffCalendarSearchBox = new TextBox { Height = 28, Font = new Font("Segoe UI", 8F), Text = "" };
			_staffCalendarSearchBox.TextChanged += (s, e) =>
			{
				_staffCalendarSearch = _staffCalendarSearchBox.Text.Trim();
				_staffCalendarSearchHint.Visible = _staffCalendarSearchBox.TextLength == 0;
				RefreshStaffCalendar();
			};
			toolbar.Controls.Add(_staffCalendarSearchBox);
			_staffCalendarSearchHint = new Label { Text = "⌕  Search plot, staff, applicant...", AutoSize = false, Height = 26, ForeColor = Color.FromArgb(130, 130, 122), BackColor = Color.FromArgb(250, 248, 244), Font = new Font("Segoe UI", 7.5F), Cursor = Cursors.IBeam };
			_staffCalendarSearchHint.Click += (s, e) => _staffCalendarSearchBox.Focus();
			toolbar.Controls.Add(_staffCalendarSearchHint);
			_staffCalendarFilterButtons = new Button[3];
			string[] filters = { "All Events", "Maintenance", "Reservations" };
			for (int i = 0; i < filters.Length; i++)
			{
				string filter = filters[i];
				Button filterButton = new Button { Text = filter, Width = i == 0 ? 88 : 96, Height = 32, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 7.5F), Cursor = Cursors.Hand, Tag = filter };
				filterButton.FlatAppearance.BorderSize = 0;
				filterButton.Click += (s, e) => { _staffCalendarFilter = filter; RefreshStaffCalendar(); };
				_staffCalendarFilterButtons[i] = filterButton;
				toolbar.Controls.Add(filterButton);
			}
			toolbar.Resize += (s, e) =>
			{
				int right = toolbar.ClientSize.Width;
				_staffCalendarActiveCheckBox.Left = Math.Max(0, right - _staffCalendarActiveCheckBox.Width);
				int filtersLeft = Math.Max(400, _staffCalendarActiveCheckBox.Left - 290);
				int filterLeft = filtersLeft;
				for (int i = 0; i < _staffCalendarFilterButtons.Length; i++)
				{
					_staffCalendarFilterButtons[i].Left = filterLeft;
					filterLeft += _staffCalendarFilterButtons[i].Width + 2;
				}
				_staffCalendarSearchBox.Left = Math.Max(395, filtersLeft - 210);
				_staffCalendarSearchBox.Width = Math.Max(120, filtersLeft - _staffCalendarSearchBox.Left - 8);
				_staffCalendarSearchHint.Left = _staffCalendarSearchBox.Left + 4;
				_staffCalendarSearchHint.Top = _staffCalendarSearchBox.Top + 1;
				_staffCalendarSearchHint.Width = Math.Max(110, _staffCalendarSearchBox.Width - 8);
			};
			layout.Controls.Add(toolbar, 0, 1);

			TableLayoutPanel content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.Transparent, Padding = new Padding(0, 4, 0, 0) };
			content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
			content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
			content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			Panel calendarCard = CreateStaffCardPanel();
			calendarCard.Margin = new Padding(0, 0, 10, 0);
			TableLayoutPanel calendarLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12, 12, 12, 8), BackColor = Color.Transparent };
			calendarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
			calendarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			calendarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
			TableLayoutPanel weekdays = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 7, RowCount = 1, BackColor = Color.Transparent };
			string[] weekdayNames = { "SUN", "MON", "TUE", "WED", "THU", "FRI", "SAT" };
			for (int i = 0; i < 7; i++)
			{
				weekdays.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 7F));
				weekdays.Controls.Add(new Label { Text = weekdayNames[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = muted, Font = new Font("Segoe UI", 7F, FontStyle.Bold) }, i, 0);
			}
			calendarLayout.Controls.Add(weekdays, 0, 0);
			_staffCalendarDaysGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 7, RowCount = 6, BackColor = Color.Transparent, Margin = Padding.Empty };
			for (int i = 0; i < 7; i++) _staffCalendarDaysGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 7F));
			for (int i = 0; i < 6; i++) _staffCalendarDaysGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 6F));
			calendarLayout.Controls.Add(_staffCalendarDaysGrid, 0, 1);
			Panel legend = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
			legend.Paint += (s, e) =>
			{
				using (Pen pen = new Pen(Color.FromArgb(226, 222, 214)))
					e.Graphics.DrawLine(pen, 0, 0, legend.ClientSize.Width, 0);
			};
			legend.Controls.Add(CreateCalendarLegendItem("Maintenance Request", Color.FromArgb(209, 239, 249), 4));
			legend.Controls.Add(CreateCalendarLegendItem("High-Priority Maintenance", Color.FromArgb(255, 222, 232), 168));
			legend.Controls.Add(CreateCalendarLegendItem("Reservation / Hold Due", Color.FromArgb(221, 237, 228), 350));
			calendarLayout.Controls.Add(legend, 0, 2);
			calendarCard.Controls.Add(calendarLayout);
			content.Controls.Add(calendarCard, 0, 0);

			_staffCalendarAgenda = CreateStaffCardPanel();
			_staffCalendarAgenda.Margin = new Padding(10, 0, 0, 0);
			content.Controls.Add(_staffCalendarAgenda, 1, 0);
			layout.Controls.Add(content, 0, 2);
			RefreshStaffCalendar();
		}

		private Button CreateCalendarActionButton(string text, bool primary)
		{
			Button button = new Button { Text = text, Width = primary ? 164 : 178, Height = 34, Top = 15, FlatStyle = FlatStyle.Flat, BackColor = primary ? Color.FromArgb(23, 65, 47) : Color.FromArgb(250, 248, 244), ForeColor = primary ? Color.White : Color.FromArgb(23, 65, 47), Font = new Font("Segoe UI", 8F, FontStyle.Bold), Cursor = Cursors.Hand };
			button.FlatAppearance.BorderColor = Color.FromArgb(205, 211, 199);
			if (primary) button.FlatAppearance.BorderSize = 0;
			return button;
		}

		private Control CreateCalendarLegendItem(string text, Color color, int left)
		{
			Panel swatch = new Panel { Left = left, Top = 15, Width = 10, Height = 10, BackColor = color, BorderStyle = BorderStyle.FixedSingle };
			Label label = new Label { Text = text, Left = left + 14, Top = 10, AutoSize = true, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 7F) };
			Panel item = new Panel { Left = left, Top = 0, Width = label.Right - left + 4, Height = 32, BackColor = Color.Transparent };
			item.Controls.Add(swatch);
			item.Controls.Add(label);
			return item;
		}

		private void ShowCalendarPreviewNotice()
		{
			MessageBox.Show("This is a sample calendar preview. Connect the database to create or update schedule records.", "Preview Only", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void ChangeStaffCalendarMonth(int monthOffset)
		{
			_staffCalendarMonth = _staffCalendarMonth.AddMonths(monthOffset);
			_staffCalendarSelectedDate = new DateTime(_staffCalendarMonth.Year, _staffCalendarMonth.Month, 1);
			RefreshStaffCalendar();
		}

		private List<StaffCalendarEvent> GetVisibleStaffCalendarEvents(DateTime? date = null)
		{
			IEnumerable<StaffCalendarEvent> events = _staffCalendarEvents.Where(item => item.Date.Year == _staffCalendarMonth.Year && item.Date.Month == _staffCalendarMonth.Month);
			if (date.HasValue) events = events.Where(item => item.Date.Date == date.Value.Date);
			if (_staffCalendarFilter == "Maintenance") events = events.Where(item => item.Type == "Maintenance");
			if (_staffCalendarFilter == "Reservations") events = events.Where(item => item.Type == "Reservation");
			if (_staffCalendarActiveOnly) events = events.Where(item => item.Status != "Completed" && item.Status != "Cancelled");
			if (!string.IsNullOrWhiteSpace(_staffCalendarSearch))
			{
				string search = _staffCalendarSearch;
				events = events.Where(item => (item.Code + " " + item.Title + " " + item.Plot + " " + item.Location + " " + item.AssignedTo).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
			}
			return events.OrderBy(item => item.Date).ThenBy(item => item.Type).ToList();
		}

		private void RefreshStaffCalendar()
		{
			if (_staffCalendarDaysGrid == null || _staffCalendarAgenda == null) return;
			_staffCalendarMonthLabel.Text = _staffCalendarMonth.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
			List<StaffCalendarEvent> monthEvents = GetVisibleStaffCalendarEvents();
			int maintenanceCount = monthEvents.Count(item => item.Type == "Maintenance");
			int reservationCount = monthEvents.Count(item => item.Type == "Reservation");
			_staffCalendarEventCountLabel.Text = maintenanceCount + " maintenance · " + reservationCount + " reservations";
			foreach (Button button in _staffCalendarFilterButtons)
			{
				bool active = (string)button.Tag == _staffCalendarFilter;
				button.BackColor = active ? Color.FromArgb(23, 65, 47) : Color.FromArgb(239, 236, 228);
				button.ForeColor = active ? Color.White : Color.FromArgb(30, 48, 40);
				button.FlatAppearance.BorderSize = 0;
			}

			foreach (Control cell in _staffCalendarDaysGrid.Controls.Cast<Control>().ToList())
			{
				_staffCalendarDaysGrid.Controls.Remove(cell);
				cell.Dispose();
			}
			DateTime firstOfMonth = new DateTime(_staffCalendarMonth.Year, _staffCalendarMonth.Month, 1);
			int weekCount = (int)Math.Ceiling(((int)firstOfMonth.DayOfWeek + DateTime.DaysInMonth(firstOfMonth.Year, firstOfMonth.Month)) / 7.0);
			_staffCalendarDaysGrid.RowCount = weekCount;
			_staffCalendarDaysGrid.RowStyles.Clear();
			for (int week = 0; week < weekCount; week++) _staffCalendarDaysGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / weekCount));
			DateTime firstCell = firstOfMonth.AddDays(-(int)firstOfMonth.DayOfWeek);
			for (int index = 0; index < weekCount * 7; index++)
			{
				DateTime date = firstCell.AddDays(index);
				DateTime selectedDate = date;
				List<StaffCalendarEvent> dayEvents = GetVisibleStaffCalendarEvents(date);
				bool inMonth = date.Month == _staffCalendarMonth.Month;
				bool isSelectedDate = date.Date == _staffCalendarSelectedDate.Date;
				Panel dayCell = new Panel { Dock = DockStyle.Fill, Margin = new Padding(2), BackColor = isSelectedDate ? Color.FromArgb(248, 250, 245) : inMonth ? Color.FromArgb(250, 248, 244) : Color.FromArgb(239, 236, 228), BorderStyle = BorderStyle.FixedSingle, Cursor = Cursors.Hand };
				if (isSelectedDate)
					dayCell.Paint += (s, e) =>
					{
						using (Pen pen = new Pen(Color.FromArgb(23, 65, 47), 2F))
							e.Graphics.DrawRectangle(pen, 1, 1, dayCell.ClientSize.Width - 3, dayCell.ClientSize.Height - 3);
					};
				Label dayNumber = new Label { Text = date.Day.ToString(CultureInfo.InvariantCulture), Left = 7, Top = 5, AutoSize = true, ForeColor = inMonth ? Color.FromArgb(30, 48, 40) : Color.FromArgb(160, 158, 150), Font = new Font("Segoe UI", 7.5F, FontStyle.Regular), Cursor = Cursors.Hand };
				dayCell.Controls.Add(dayNumber);
				if (dayEvents.Count > 0) dayCell.Controls.Add(new Label { Text = dayEvents.Count.ToString(CultureInfo.InvariantCulture), Left = 0, Top = 5, Width = 20, Height = 14, Anchor = AnchorStyles.Top | AnchorStyles.Right, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(150, 140, 120), Font = new Font("Segoe UI", 6.5F) });
				int visibleEventCount = Math.Min(2, dayEvents.Count);
				for (int i = 0; i < visibleEventCount; i++)
				{
					StaffCalendarEvent calendarEvent = dayEvents[i];
					Color eventColor = calendarEvent.Type == "Reservation" ? Color.FromArgb(221, 237, 228) : calendarEvent.IsHighPriority ? Color.FromArgb(255, 222, 232) : Color.FromArgb(209, 239, 249);
					Label eventLabel = new Label { Text = calendarEvent.Title, Left = 5, Top = 28 + i * 20, Width = Math.Max(45, dayCell.ClientSize.Width - 10), Height = 16, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AutoEllipsis = true, BackColor = eventColor, ForeColor = Color.FromArgb(45, 70, 65), Font = new Font("Segoe UI", 6.5F), Cursor = Cursors.Hand };
					dayCell.Controls.Add(eventLabel);
					eventLabel.Click += (s, e) => SelectStaffCalendarDate(selectedDate);
				}
				dayCell.Click += (s, e) => SelectStaffCalendarDate(selectedDate);
				dayNumber.Click += (s, e) => SelectStaffCalendarDate(selectedDate);
				_staffCalendarDaysGrid.Controls.Add(dayCell, index % 7, index / 7);
			}
			RefreshStaffCalendarAgenda();
		}

		private void SelectStaffCalendarDate(DateTime date)
		{
			_staffCalendarSelectedDate = date;
			if (date.Month != _staffCalendarMonth.Month || date.Year != _staffCalendarMonth.Year)
				_staffCalendarMonth = new DateTime(date.Year, date.Month, 1);
			RefreshStaffCalendar();
		}

		private void RefreshStaffCalendarAgenda()
		{
			foreach (Control control in _staffCalendarAgenda.Controls.Cast<Control>().ToList())
			{
				_staffCalendarAgenda.Controls.Remove(control);
				control.Dispose();
			}
			_staffCalendarAgenda.Padding = new Padding(16, 16, 16, 12);
			_staffCalendarAgenda.Controls.Add(new Label { Text = "S E L E C T E D   D A Y   A G E N D A", Left = 16, Top = 16, AutoSize = true, ForeColor = Color.FromArgb(23, 65, 47), Font = new Font("Segoe UI", 7F, FontStyle.Bold) });
			_staffCalendarAgenda.Controls.Add(new Label { Text = _staffCalendarSelectedDate.ToString("dddd, MMMM d, yyyy", CultureInfo.InvariantCulture), Left = 16, Top = 36, Width = Math.Max(180, _staffCalendarAgenda.ClientSize.Width - 32), Height = 28, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.FromArgb(30, 48, 40), Font = new Font("Georgia", 13F, FontStyle.Bold) });
			List<StaffCalendarEvent> dayEvents = GetVisibleStaffCalendarEvents(_staffCalendarSelectedDate);
			_staffCalendarAgenda.Controls.Add(new Label { Text = dayEvents.Count + (dayEvents.Count == 1 ? " scheduled item" : " scheduled items"), Left = 16, Top = 69, AutoSize = true, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 7.5F) });
			Panel divider = new Panel { Left = 16, Top = 94, Width = Math.Max(120, _staffCalendarAgenda.ClientSize.Width - 32), Height = 1, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = Color.FromArgb(226, 222, 214) };
			_staffCalendarAgenda.Controls.Add(divider);
			int top = 108;
			foreach (StaffCalendarEvent calendarEvent in dayEvents)
			{
				AddStaffCalendarAgendaEvent(calendarEvent, top);
				top += 148;
			}
			if (dayEvents.Count == 0)
				_staffCalendarAgenda.Controls.Add(new Label { Text = "No scheduled items for this day.", Left = 16, Top = 116, AutoSize = true, ForeColor = Color.FromArgb(103, 105, 97), Font = new Font("Segoe UI", 8F) });
		}

		private void AddStaffCalendarAgendaEvent(StaffCalendarEvent calendarEvent, int top)
		{
			Color ink = Color.FromArgb(30, 48, 40);
			Color muted = Color.FromArgb(103, 105, 97);
			Color statusColor = calendarEvent.Status == "Pending" ? Color.FromArgb(174, 76, 0) : Color.FromArgb(23, 65, 47);
			_staffCalendarAgenda.Controls.Add(new Label { Text = calendarEvent.Code + "  ·  " + calendarEvent.Type, Left = 16, Top = top, AutoSize = true, ForeColor = ink, Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
			_staffCalendarAgenda.Controls.Add(new Label { Text = calendarEvent.Status, Left = Math.Max(100, _staffCalendarAgenda.ClientSize.Width - 112), Top = top, Width = 96, Height = 18, Anchor = AnchorStyles.Top | AnchorStyles.Right, TextAlign = ContentAlignment.TopRight, ForeColor = statusColor, Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
			_staffCalendarAgenda.Controls.Add(new Label { Text = calendarEvent.Title, Left = 16, Top = top + 23, Width = Math.Max(140, _staffCalendarAgenda.ClientSize.Width - 32), Height = 22, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = ink, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
			string detail = calendarEvent.Type == "Maintenance"
				? calendarEvent.Location + " · Assigned: " + calendarEvent.AssignedTo
				: calendarEvent.Plot + " · " + calendarEvent.Location;
			_staffCalendarAgenda.Controls.Add(new Label { Text = detail, Left = 16, Top = top + 47, Width = Math.Max(140, _staffCalendarAgenda.ClientSize.Width - 32), Height = 34, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = muted, Font = new Font("Segoe UI", 7.5F) });
			Button action = new Button { Text = calendarEvent.Type == "Maintenance" ? "✓  Mark Complete" : "✓  Confirm Reservation", Left = 16, Top = top + 88, Width = calendarEvent.Type == "Maintenance" ? 142 : 164, Height = 28, BackColor = Color.FromArgb(23, 65, 47), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), Cursor = Cursors.Hand };
			action.FlatAppearance.BorderSize = 0;
			action.Click += (s, e) => ShowCalendarPreviewNotice();
			_staffCalendarAgenda.Controls.Add(action);
			Panel separator = new Panel { Left = 16, Top = top + 128, Width = Math.Max(120, _staffCalendarAgenda.ClientSize.Width - 32), Height = 1, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = Color.FromArgb(226, 222, 214) };
			_staffCalendarAgenda.Controls.Add(separator);
		}


		private void SetActiveNavigationButton(Button activeButton)
		{
			Button[] navButtons = btnCalendar == null
				? new[] { btnDashboard, btnBurialPlots, btnClassification, btnReservations, btnFamilies, btnMaintenance, btnPayments, btnReports, btnSettings }
				: new[] { btnDashboard, btnCalendar, btnBurialPlots, btnClassification, btnReservations, btnFamilies, btnMaintenance, btnPayments, btnReports, btnSettings };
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
			if (pnlStaffDashboard != null) pnlStaffDashboard.Visible = false;
			if (pnlStaffCalendar != null) pnlStaffCalendar.Visible = false;
			if (pnlStaffReservations != null) pnlStaffReservations.Visible = false;
			if (pnlStaffMaintenance != null) pnlStaffMaintenance.Visible = false;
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

		private void btnCreateMaintenanceRequest_Click(object sender, EventArgs e)
		{
			try
			{
				if (ActionDialogs.ShowCreateMaintenanceDialog(_facade))
					BindFirstDataGrid(pnlMaintenancePage, _facade.LoadMaintenanceRequests());
			}
			catch (Exception ex)
			{
				MessageBox.Show("Could not open the maintenance form: " + ex.Message, "Maintenance Form Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnAddFamily_Click(object sender, EventArgs e)
		{
			try
			{
				if (ActionDialogs.ShowRegisterFamilyDeedDialog(_facade))
				{
					BindFirstDataGrid(pnlFamiliesOwnershipPage, _facade.LoadFamiliesAndOwnership());
					LoadPlotsViaFacade();
					UpdateKpiCardsViaFacade();
					RefreshAdminDashboard();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Could not open the family form: " + ex.Message, "Family Form Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnAddReservation_Click(object sender, EventArgs e)
		{
			try
			{
				if (ActionDialogs.ShowNewReservationDialog(_facade))
				{
					BindFirstDataGrid(pnlReservationsPage, _facade.LoadReservations());
					LoadPlotsViaFacade();
					UpdateKpiCardsViaFacade();
					RefreshAdminDashboard();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Could not open the reservation form: " + ex.Message, "Reservation Form Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnDashboard_Click(object sender, EventArgs e)
		{
			if (_isStaffUser)
			{
				ShowPage(pnlStaffDashboard);
				return;
			}
			ShowPage(tlpDashboard);
			UpdateKpiCardsViaFacade();
		}
		private void btnBurialPlots_Click(object sender, EventArgs e) { ShowPage(pnlBurialPlotsPage); LoadPlotsViaFacade(); UpdateKpiCardsViaFacade(); }
		private void btnClassification_Click(object sender, EventArgs e) => ShowPage(pnlGraveClassificationPage);
		private void btnReservations_Click(object sender, EventArgs e)
		{
			if (_isStaffUser)
			{
				ShowPage(pnlStaffReservations);
				SetActiveNavigationButton(btnReservations);
				return;
			}

			ShowPage(pnlReservationsPage);
			try { BindFirstDataGrid(pnlReservationsPage, _facade.LoadReservations()); } catch { }
			UpdateKpiCardsViaFacade();
		}
		private void btnFamilies_Click(object sender, EventArgs e) { ShowPage(pnlFamiliesOwnershipPage); try { BindFirstDataGrid(pnlFamiliesOwnershipPage, _facade.LoadFamiliesAndOwnership()); } catch { } }
		private void btnMaintenance_Click(object sender, EventArgs e)
		{
			if (_isStaffUser)
			{
				ShowPage(pnlStaffMaintenance);
				SetActiveNavigationButton(btnMaintenance);
				return;
			}

			ShowPage(pnlMaintenancePage);
			try { BindFirstDataGrid(pnlMaintenancePage, _facade.LoadMaintenanceRequests()); } catch { }
		}
		private void btnPayments_Click(object sender, EventArgs e) { ShowPage(pnlPaymentsPage); LoadPaymentsViaFacade(); UpdateKpiCardsViaFacade(); }
		private void btnReports_Click(object sender, EventArgs e) { ShowPage(pnlReportsPage); try { BindFirstDataGrid(pnlReportsPage, _facade.LoadAuditLogs()); } catch { } UpdateKpiCardsViaFacade(); }
		private void btnSettings_Click(object sender, EventArgs e)
		{
			ShowPage(pnlSettingsPage);
			try
			{
				BindFirstDataGrid(pnlSettingsPage, _facade.LoadEmployeeDirectory());
			}
			catch { }
		}


		private void LoadPlotsViaFacade()
		{
			try
			{
				BindFirstDataGrid(pnlBurialPlotsPage, _facade.LoadPlotInventory());
				FilterFirstDataGrid(pnlBurialPlotsPage, txtPlotSearch.Text.Trim());
			}
			catch { }
		}

		private void InitializeBurialPlotActions()
		{
			colActions.DataPropertyName = null;
			dgvBurialPlots.CellPainting += dgvBurialPlots_CellPainting;
			dgvBurialPlots.CellMouseClick += dgvBurialPlots_CellMouseClick;
			dgvBurialPlots.CellMouseMove += (s, e) =>
			{
				if (e.RowIndex >= 0 && e.ColumnIndex == colActions.Index)
					dgvBurialPlots.Cursor = Cursors.Hand;
				else
					dgvBurialPlots.Cursor = Cursors.Default;
			};
		}

		private void dgvBurialPlots_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex != colActions.Index) return;

			e.Handled = true;
			e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

			Rectangle bounds = e.CellBounds;
			int buttonSize = 24;
			int left = bounds.Left + Math.Max(4, (bounds.Width - buttonSize * 2) / 2);
			int top = bounds.Top + (bounds.Height - buttonSize) / 2;
			string[] glyphs = { "\uE7B3", "\uE74D" };
			Color[] colors = { Color.FromArgb(55, 105, 78), Color.FromArgb(175, 74, 74) };

			using (Font iconFont = new Font("Segoe MDL2 Assets", 9F, FontStyle.Regular))
			{
				for (int i = 0; i < glyphs.Length; i++)
				{
					Rectangle iconBounds = new Rectangle(left + i * buttonSize, top, buttonSize, buttonSize);
					using (SolidBrush brush = new SolidBrush(colors[i]))
						e.Graphics.DrawString(glyphs[i], iconFont, brush, iconBounds, new StringFormat
						{
							Alignment = StringAlignment.Center,
							LineAlignment = StringAlignment.Center
						});
				}
			}
		}

		private void InitializeFamiliesOwnershipActions()
		{
			colFamilyID.DisplayIndex = 0;
			colFamilyName.DisplayIndex = 1;
			colRepresentative.DisplayIndex = 2;
			colOwnedPlots.DisplayIndex = 3;
			colDeedStatus.DisplayIndex = 4;
			colLegalDocuments.DisplayIndex = 5;
			colFamilyActions.DisplayIndex = 6;

			Color tableBackColor = Color.FromArgb(237, 233, 221);
			Color rowBackColor = Color.FromArgb(250, 249, 245);
			Color textColor = Color.FromArgb(47, 60, 52);
			dgvFamiliesOwnership.BackgroundColor = tableBackColor;
			dgvFamiliesOwnership.GridColor = tableBackColor;
			dgvFamiliesOwnership.EnableHeadersVisualStyles = false;
			dgvFamiliesOwnership.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
			{
				Alignment = DataGridViewContentAlignment.MiddleLeft,
				BackColor = tableBackColor,
				ForeColor = Color.FromArgb(94, 100, 94),
				Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
				SelectionBackColor = tableBackColor,
				SelectionForeColor = Color.FromArgb(94, 100, 94),
				WrapMode = DataGridViewTriState.False
			};
			dgvFamiliesOwnership.DefaultCellStyle = new DataGridViewCellStyle
			{
				Alignment = DataGridViewContentAlignment.MiddleLeft,
				BackColor = rowBackColor,
				ForeColor = textColor,
				Font = new Font("Segoe UI", 8.5F),
				SelectionBackColor = rowBackColor,
				SelectionForeColor = textColor,
				WrapMode = DataGridViewTriState.False
			};
			dgvFamiliesOwnership.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
			{
				BackColor = Color.FromArgb(243, 240, 231),
				ForeColor = textColor,
				SelectionBackColor = Color.FromArgb(243, 240, 231),
				SelectionForeColor = textColor
			};
			dgvFamiliesOwnership.CellPainting += dgvFamiliesOwnership_CellPainting;
			dgvFamiliesOwnership.CellMouseClick += dgvFamiliesOwnership_CellMouseClick;
			dgvFamiliesOwnership.CellMouseMove += (s, e) =>
			{
				dgvFamiliesOwnership.Cursor = e.RowIndex >= 0 && e.ColumnIndex == colFamilyActions.Index
					? Cursors.Hand
					: Cursors.Default;
			};
		}

		private DataTable CreateFamiliesOwnershipDisplayTable(DataTable source)
		{
			DataTable display = new DataTable();
			display.Columns.Add("family_id");
			display.Columns.Add("family_name");
			display.Columns.Add("representative");
			display.Columns.Add("owned_plots");
			display.Columns.Add("deed_status");
			display.Columns.Add("legal_documents");

			foreach (DataRow row in source.Rows)
			{
				string familyId = GetColumnValue(row, "family_id", "family_code", "");
				string familyName = GetColumnValue(row, "family_name", "name", "");
				string representative = GetColumnValue(row, "primary_contact", "representative_name", "representative", "contact_no", "");
				string ownedPlots = GetColumnValue(row, "owned_plots", "plot_codes", "plot_code", "");
				string deedStatus = GetColumnValue(row, "deed_status", "title_status", "ownership_status");
				if (string.IsNullOrWhiteSpace(deedStatus)) deedStatus = GetColumnValue(row, "deed_number");
				if (string.IsNullOrWhiteSpace(deedStatus)) deedStatus = "Registered";
				string legalDocuments = GetColumnValue(row, "legal_documents", "deed_reference");
				if (string.IsNullOrWhiteSpace(legalDocuments)) legalDocuments = GetColumnValue(row, "deed_number");
				if (string.IsNullOrWhiteSpace(legalDocuments)) legalDocuments = "Pending Deed";

				display.Rows.Add(familyId, familyName, representative, ownedPlots, deedStatus, legalDocuments);
			}
			return display;
		}

		private static string GetColumnValue(DataRow row, params string[] candidates)
		{
			foreach (string name in candidates)
			{
				if (row.Table.Columns.Contains(name) && row[name] != DBNull.Value)
				{
					string value = row[name].ToString().Trim();
					if (!string.IsNullOrWhiteSpace(value)) return value;
				}
			}
			return string.Empty;
		}

		private void dgvFamiliesOwnership_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex != colFamilyActions.Index) return;

			Rectangle bounds = dgvFamiliesOwnership.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
			int buttonSize = 24;
			int left = bounds.Left + Math.Max(4, (bounds.Width - buttonSize * 2) / 2);
			if (e.X < left - bounds.Left || e.X >= left - bounds.Left + buttonSize) return;

			DataGridViewRow row = dgvFamiliesOwnership.Rows[e.RowIndex];
			ActionDialogs.ShowFamilyOwnershipDossierDialog(
				row.Cells[colFamilyID.Index].Value?.ToString(),
				row.Cells[colFamilyName.Index].Value?.ToString(),
				row.Cells[colRepresentative.Index].Value?.ToString(),
				row.Cells[colOwnedPlots.Index].Value?.ToString(),
				row.Cells[colDeedStatus.Index].Value?.ToString(),
				row.Cells[colLegalDocuments.Index].Value?.ToString());
		}

		private void dgvFamiliesOwnership_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex != colFamilyActions.Index) return;

			e.Handled = true;
			e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

			Rectangle bounds = e.CellBounds;
			int buttonSize = 24;
			int left = bounds.Left + Math.Max(4, (bounds.Width - buttonSize * 2) / 2);
			int top = bounds.Top + (bounds.Height - buttonSize) / 2;
			string[] glyphs = { "\uE7B3", "\uE74D" };
			Color[] colors = { Color.FromArgb(55, 105, 78), Color.FromArgb(175, 74, 74) };

			using (Font iconFont = new Font("Segoe MDL2 Assets", 9F, FontStyle.Regular))
			{
				for (int i = 0; i < glyphs.Length; i++)
				{
					Rectangle iconBounds = new Rectangle(left + i * buttonSize, top, buttonSize, buttonSize);
					using (SolidBrush brush = new SolidBrush(colors[i]))
						e.Graphics.DrawString(glyphs[i], iconFont, brush, iconBounds, new StringFormat
						{
							Alignment = StringAlignment.Center,
							LineAlignment = StringAlignment.Center
						});
				}
			}
		}

		private void dgvBurialPlots_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex != colActions.Index) return;

			int buttonSize = 24;
			Rectangle cellBounds = dgvBurialPlots.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
			int left = Math.Max(4, (cellBounds.Width - buttonSize * 2) / 2);
			int actionIndex = (e.Location.X - left) / buttonSize;
			if (actionIndex < 0 || actionIndex > 1) return;

			DataGridViewRow row = dgvBurialPlots.Rows[e.RowIndex];
			string plotCode = row.Cells[colPlotID.Index].Value?.ToString() ?? string.Empty;
			if (string.IsNullOrWhiteSpace(plotCode)) return;

			if (actionIndex == 0)
			{
				DataRowView plotData = row.DataBoundItem as DataRowView;
				string plotInfo = plotData != null && plotData.Row.Table.Columns.Contains("plot_valuation")
					? "₱" + Convert.ToDecimal(plotData["plot_valuation"]).ToString("N2")
					: row.Cells[colDateRegistered.Index].Value?.ToString() ?? string.Empty;
				ActionDialogs.ShowBurialPlotDetailsDialog(
					plotCode,
					row.Cells[colSection.Index].Value?.ToString(),
					row.Cells[colPlotType.Index].Value?.ToString(),
					row.Cells[colStatu.Index].Value?.ToString(),
					plotData != null && plotData.Row.Table.Columns.Contains("occupant_name") ? plotData["occupant_name"].ToString() : row.Cells[colOccupant.Index].Value?.ToString(),
					plotData != null && plotData.Row.Table.Columns.Contains("owner_family") ? plotData["owner_family"].ToString() : string.Empty,
					plotInfo,
					plotData != null && plotData.Row.Table.Columns.Contains("plot_notes") ? plotData["plot_notes"].ToString() : string.Empty);
				return;
			}

			if (MessageBox.Show(
				"Hide burial plot " + plotCode + " from this screen? Its database record will be kept unchanged for backup and recovery.",
				"Hide Burial Plot", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				_hiddenBurialPlotCodes.Add(plotCode);
				FilterFirstDataGrid(pnlBurialPlotsPage, txtPlotSearch.Text.Trim());
			}
		}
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
				SetPlotStatusFilterCounts(totalPlots, availPlots, occPlots, resvPlots);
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

		private void InitializeRecentRecords()
		{
			dgvRecentRecords.CellClick += dgvRecentRecords_CellClick;
			txtSearchRecords.TextChanged += (s, e) => FilterFirstDataGrid(pnlRecentRecords, txtSearchRecords.Text.Trim());
			dgvRecentRecords.Location = new Point(12, 132);
			dgvRecentRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			pnlRecentRecords.Resize += (s, e) =>
				dgvRecentRecords.Size = new Size(Math.Max(100, pnlRecentRecords.ClientSize.Width - 24), Math.Max(80, pnlRecentRecords.ClientSize.Height - 144));
			dgvRecentRecords.Size = new Size(Math.Max(100, pnlRecentRecords.ClientSize.Width - 24), Math.Max(80, pnlRecentRecords.ClientSize.Height - 144));
			WireActionButtonByText(tlpDashboard, "View all plots", (s, e) =>
			{
				SetActiveNavigationButton(btnBurialPlots);
				btnBurialPlots_Click(btnBurialPlots, EventArgs.Empty);
			});
		}

		private void BindRecentRecords(DataTable records)
		{
			DataGridViewColumn[] columns = { colDate, colName, colType, colStatus, colAction };
			string[] properties = { "record_date", "actor_name", "record_type", "status_label", "action_text" };
			for (int i = 0; i < columns.Length; i++)
				columns[i].DataPropertyName = properties[i];

			dgvRecentRecords.AutoGenerateColumns = false;
			dgvRecentRecords.DataSource = records;
			lblRecentSubtitle.Text = records.Rows.Count == 0
				? "No plot records are available yet."
				: "Showing " + records.Rows.Count + " plot records.";
		}

		private void dgvRecentRecords_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index) return;
			DataGridViewRow row = dgvRecentRecords.Rows[e.RowIndex];
			if (!(row.DataBoundItem is DataRowView record)) return;

			ActionDialogs.ShowBurialPlotDetailsDialog(
				record["plot_code"].ToString(),
				record["section_grid"].ToString(),
				record["classification_name"].ToString(),
					record["current_status"].ToString(),
				record["occupant_name"].ToString(),
				record["owner_family"].ToString(),
				"₱" + Convert.ToDecimal(record["plot_valuation"]).ToString("N2"),
				record["plot_notes"].ToString());
		}

		private void RefreshAdminDashboard()
		{
			try
			{
				BindRecentRecords(_facade.LoadDashboardRecentRecords());
			}
			catch (Exception ex)
			{
				lblRecentSubtitle.Text = "Could not load plot records: " + ex.Message;
			}

			try
			{
				DataRow summary = _facade.LoadDashboardSummary();
				if (summary != null)
				{
					int total = Convert.ToInt32(summary["total_plots"]);
					int occ = Convert.ToInt32(summary["occupied_plots"]);
					int resvCount = _facade.LoadReservations().Rows.Count;
					int txnCount = _facade.LoadPaymentLedger().Rows.Count;
					int pct = total > 0 ? (int)Math.Round((occ * 100.0) / total) : 0;

					SetCardValueByTitle(tlpDashboard, "Total Burial Plots", total.ToString("D2"));
					SetCardValueByTitle(tlpDashboard, "Occupied Plots", occ.ToString("D2"));
					SetCardValueByTitle(tlpDashboard, "Reservations", resvCount.ToString("D2"));
					SetCardValueByTitle(tlpDashboard, "Recent Transactions", txnCount.ToString("D2"));

					// Update "% of total" subtitle under Occupied Plots
					UpdateLabelTextByPrefix(tlpDashboard, "% of total", $"{pct}% of total");
				}

				// Keep dashboard records independent from the KPI summary query.
			}
			catch { }
		}

		private void UpdateLabelTextByPrefix(Control parent, string containsText, string newText)
		{
			foreach (Control ctrl in parent.Controls)
			{
				if (ctrl is Label lbl && lbl.Text.IndexOf(containsText, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					lbl.Text = newText;
					return;
				}
				if (ctrl.HasChildren) UpdateLabelTextByPrefix(ctrl, containsText, newText);
			}
		}

		private void InitializeSettingsNavigation()
		{
			Button[] settingsButtons =
			{
				btnSettingsGeneral, btnSettingsCemeteryInfo, btnSettingsUserProfile,
				btnSettingsAccountManagement, btnSettingsNotifications, btnSettingsSystemPreferences
			};
			foreach (Button button in settingsButtons)
			{
				button.Click -= SettingsNavigationButton_Click;
				button.Click += SettingsNavigationButton_Click;
			}

			btnSettingsSaveAll.Click -= btnSettingsSaveAll_Click;
			btnSettingsSaveAll.Click += btnSettingsSaveAll_Click;
			btnSettingsCancel.Click -= btnSettingsCancel_Click;
			btnSettingsCancel.Click += btnSettingsCancel_Click;
			SetActiveSettingsButton(btnSettingsGeneral);
		}

		private void SettingsNavigationButton_Click(object sender, EventArgs e)
		{
			if (!(sender is Button clickedButton)) return;
			SetActiveSettingsButton(clickedButton);

			if (clickedButton == btnSettingsCemeteryInfo)
				ShowCemeteryInformation();
			else if (clickedButton == btnSettingsUserProfile)
				ShowUserProfile();
			else if (clickedButton == btnSettingsAccountManagement)
				ShowAccountManagement();
			else if (clickedButton == btnSettingsNotifications)
				ShowNotifications();
			else if (clickedButton == btnSettingsSystemPreferences)
				ShowSystemPreferences();
			else
				ShowGeneralSettings();
		}

		private void SetActiveSettingsButton(Button activeButton)
		{
			Button[] settingsButtons =
			{
				btnSettingsGeneral, btnSettingsCemeteryInfo, btnSettingsUserProfile,
				btnSettingsAccountManagement, btnSettingsNotifications, btnSettingsSystemPreferences
			};
			foreach (Button button in settingsButtons)
			{
				bool isActive = button == activeButton;
				button.BackColor = isActive ? Color.FromArgb(23, 65, 47) : Color.FromArgb(237, 233, 221);
				button.ForeColor = isActive ? Color.White : Color.FromArgb(30, 48, 40);
			}
		}

		private void ShowGeneralSettings()
		{
			lblSettingsDetailTitle.Text = "General Settings";
			lblSettingsDetailSubtitle.Text = "Localization and regional formatting for TAHANAN";

			Control[] generalControls =
			{
				pnlSettingsDisplayDivider, txtSettingsDisplayName, lblSettingsDisplayName,
				lblSettingsTimezone, txtSettingsTimezone, lblSettingsBaseCurrency, txtSettingsBaseCurrency,
				lblSettingsDefaultLanguage, cmbSettingsDefaultLanguage, pnlSettingsBottomDivider,
				btnSettingsCancel, btnSettingsSaveAll
			};
			foreach (Control control in generalControls) control.Visible = true;
			pnlSettingsBottomDivider.Visible = true;
			foreach (Control control in _cemeteryInfoControls) control.Visible = false;
			foreach (Control control in _profileControls) control.Visible = false;
			foreach (Control control in _accountManagementControls) control.Visible = false;
			foreach (Control control in _notificationControls) control.Visible = false;
			foreach (Control control in _systemPreferenceControls) control.Visible = false;
		}

		private void ShowCemeteryInformation()
		{
			lblSettingsDetailTitle.Text = "Cemetery Information";
			lblSettingsDetailSubtitle.Text = "Official institutional identity printed on deeds and official receipts";

			Control[] generalControls =
			{
				pnlSettingsDisplayDivider, txtSettingsDisplayName, lblSettingsDisplayName,
				lblSettingsTimezone, txtSettingsTimezone, lblSettingsBaseCurrency, txtSettingsBaseCurrency,
				lblSettingsDefaultLanguage, cmbSettingsDefaultLanguage
			};
			foreach (Control control in generalControls) control.Visible = false;
			pnlSettingsBottomDivider.Visible = false;
			foreach (Control control in _profileControls) control.Visible = false;
			foreach (Control control in _accountManagementControls) control.Visible = false;
			foreach (Control control in _notificationControls) control.Visible = false;
			foreach (Control control in _systemPreferenceControls) control.Visible = false;

			if (_cemeteryInfoControls.Count == 0)
				CreateCemeteryInformationControls();
			foreach (Control control in _cemeteryInfoControls) control.Visible = true;
		}

		private void CreateCemeteryInformationControls()
		{
			Panel divider = CreateSettingsDivider(20, 90);

			TextBox name = CreateSettingsTextBox(20, 125);
			name.Text = "Tahanan Memorial Sanctuary & Gardens";
			TextBox motto = CreateSettingsTextBox(20, 125);
			motto.Text = "Preserving memories, one record at a time.";

			TextBox address = CreateSettingsTextBox(20, 205);
			address.Text = "Km. 14 Buhangin-Cabantian Road, Buhangin, Davao City";
			address.Tag = "full";

			TextBox telephone = CreateSettingsTextBox(20, 285);
			telephone.Text = "+63 82 224-4567 / +63 917 555-TAHAN";
			TextBox email = CreateSettingsTextBox(20, 285);
			email.Text = "records@tahanan.ph";

			TextBox license = CreateSettingsTextBox(20, 350);
			license.Text = "HLURB-CR-2018-0941 / DOH-SAN-2019-112";
			TextBox landArea = CreateSettingsTextBox(20, 350);
			landArea.Text = "14.5 Hectares (120 Developed Plots / 450 Future Expansion)";

			Control[] controls =
			{
				divider,
				CreateSettingsLabel("CEMETERY SANCTUARY NAME", 20, 100), name,
				CreateSettingsLabel("TAGLINE / MOTTO", 20, 100), motto,
				CreateSettingsLabel("SANCTUARY PHYSICAL ADDRESS", 20, 180), address,
				CreateSettingsLabel("CONTACT TELEPHONE", 20, 260), telephone,
				CreateSettingsLabel("OFFICIAL REGISTRY EMAIL", 20, 260), email,
				CreateSettingsLabel("HLURB / DOH LICENSE #", 20, 325), license,
				CreateSettingsLabel("TOTAL LAND SURVEY AREA", 20, 325), landArea
			};

			foreach (Control control in controls)
			{
				_cemeteryInfoControls.Add(control);
				pnlSettingsDetail.Controls.Add(control);
			}
			pnlSettingsDetail.Resize += (s, e) => PositionCemeteryFields();
			PositionCemeteryFields();
		}

		private void PositionCemeteryFields()
		{
			if (_cemeteryInfoControls.Count == 0) return;
			int usableWidth = Math.Max(300, pnlSettingsDetail.ClientSize.Width - 40);
			int columnGap = 16;
			int columnWidth = (usableWidth - columnGap) / 2;

			Panel divider = _cemeteryInfoControls[0] as Panel;
			divider.Width = usableWidth;

			SetCemeteryField(1, 20, columnWidth);
			SetCemeteryField(3, 20 + columnWidth + columnGap, columnWidth);

			Label addressLabel = _cemeteryInfoControls[5] as Label;
			TextBox address = _cemeteryInfoControls[6] as TextBox;
			addressLabel.Width = usableWidth;
			address.Width = usableWidth;

			SetCemeteryField(7, 20, columnWidth);
			SetCemeteryField(9, 20 + columnWidth + columnGap, columnWidth);
			SetCemeteryField(11, 20, columnWidth);
			SetCemeteryField(13, 20 + columnWidth + columnGap, columnWidth);
		}

		private void SetCemeteryField(int labelIndex, int x, int width)
		{
			Control label = _cemeteryInfoControls[labelIndex];
			Control field = _cemeteryInfoControls[labelIndex + 1];
			label.Left = x;
			label.Width = width;
			field.Left = x;
			field.Width = width;
		}

		private Label CreateSettingsLabel(string text, int x, int y)
		{
			return new Label
			{
				BackColor = Color.Transparent,
				Font = new Font("Segoe UI", 9F, FontStyle.Bold),
				ForeColor = Color.FromArgb(30, 48, 40),
				Location = new Point(x, y),
				Size = new Size(300, 20),
				Text = text,
				TextAlign = ContentAlignment.MiddleLeft
			};
		}

		private TextBox CreateSettingsTextBox(int x, int y)
		{
			return new TextBox
			{
				BackColor = Color.FromArgb(250, 248, 242),
				BorderStyle = BorderStyle.FixedSingle,
				Font = new Font("Segoe UI", 10.2F, FontStyle.Regular),
				ForeColor = Color.FromArgb(30, 48, 40),
				Location = new Point(x, y),
				Size = new Size(300, 30)
			};
		}

		private Panel CreateSettingsDivider(int x, int y)
		{
			return new Panel
			{
				BackColor = Color.FromArgb(220, 216, 203),
				Location = new Point(x, y),
				Size = new Size(500, 1)
			};
		}

		private void btnSettingsSaveAll_Click(object sender, EventArgs e)
		{
			if (lblSettingsDetailTitle.Text == "System Preferences")
			{
				int reservationDays;
				int archiveYears;
				if (!int.TryParse(_systemPreferenceFields[0].Text, out reservationDays) || reservationDays < 1 || reservationDays > 365 ||
					!int.TryParse(_systemPreferenceFields[1].Text, out archiveYears) || archiveYears < 1 || archiveYears > 500)
				{
					MessageBox.Show("Enter a reservation hold from 1 to 365 days and an archive period from 1 to 500 years.", "Invalid Preferences", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				_savedSystemPreferenceValues[0] = reservationDays.ToString();
				_savedSystemPreferenceValues[1] = archiveYears.ToString();
				MessageBox.Show("System preferences saved for this session.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			if (lblSettingsDetailTitle.Text == "Notification Alerts")
			{
				for (int i = 0; i < _notificationOptions.Length; i++)
					_savedNotificationOptions[i] = _notificationOptions[i].Checked;
				MessageBox.Show("Notification preferences saved for this session.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			if (lblSettingsDetailTitle.Text == "Authorized Employee Directory")
			{
				MessageBox.Show("Employee records are saved to the database when you select Authorize Employee.", "Employee Directory", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			MessageBox.Show("Settings saved successfully.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void btnSettingsCancel_Click(object sender, EventArgs e)
		{
			if (lblSettingsDetailTitle.Text == "Cemetery Information")
			{
				string[] values =
				{
					"Tahanan Memorial Sanctuary & Gardens",
					"Preserving memories, one record at a time.",
					"Km. 14 Buhangin-Cabantian Road, Buhangin, Davao City",
					"+63 82 224-4567 / +63 917 555-TAHAN",
					"records@tahanan.ph",
					"HLURB-CR-2018-0941 / DOH-SAN-2019-112",
					"14.5 Hectares (120 Developed Plots / 450 Future Expansion)"
				};
				int[] fieldIndexes = { 2, 4, 6, 8, 10, 12, 14 };
				for (int i = 0; i < fieldIndexes.Length; i++)
					if (_cemeteryInfoControls[fieldIndexes[i]] is TextBox field)
						field.Text = values[i];
			}
			else if (lblSettingsDetailTitle.Text == "Administrator Profile" && _profileControls.Count > 5)
			{
				(_profileControls[3] as TextBox).Text = "Jmae Casinginan";
				(_profileControls[5] as TextBox).Text = "jmaecasinginan@gmail.com";
			}
			else if (lblSettingsDetailTitle.Text == "Notification Alerts" && _savedNotificationOptions != null)
			{
				for (int i = 0; i < _notificationOptions.Length; i++)
					_notificationOptions[i].Checked = _savedNotificationOptions[i];
			}
			else if (lblSettingsDetailTitle.Text == "System Preferences" && _savedSystemPreferenceValues != null)
			{
				for (int i = 0; i < _systemPreferenceFields.Length; i++)
					_systemPreferenceFields[i].Text = _savedSystemPreferenceValues[i];
			}
		}

		private void ShowUserProfile()
		{
			lblSettingsDetailTitle.Text = "Administrator Profile";
			lblSettingsDetailSubtitle.Text = "Personal details for active administrator session";

			Control[] generalControls =
			{
				pnlSettingsDisplayDivider, txtSettingsDisplayName, lblSettingsDisplayName,
				lblSettingsTimezone, txtSettingsTimezone, lblSettingsBaseCurrency, txtSettingsBaseCurrency,
				lblSettingsDefaultLanguage, cmbSettingsDefaultLanguage
			};
			foreach (Control control in generalControls) control.Visible = false;
			foreach (Control control in _cemeteryInfoControls) control.Visible = false;
			foreach (Control control in _accountManagementControls) control.Visible = false;
			foreach (Control control in _notificationControls) control.Visible = false;
			foreach (Control control in _systemPreferenceControls) control.Visible = false;
			pnlSettingsBottomDivider.Visible = false;

			if (_profileControls.Count == 0)
				CreateUserProfileControls();
			foreach (Control control in _profileControls) control.Visible = true;
		}

		private void CreateUserProfileControls()
		{
			int usableWidth = Math.Max(300, pnlSettingsDetail.ClientSize.Width - 40);
			Panel divider = CreateSettingsDivider(20, 90);
			Panel profileCard = new Panel
			{
				BackColor = Color.White,
				Location = new Point(20, 106),
				Size = new Size(usableWidth, 100)
			};

			Label initials = new Label
			{
				BackColor = Color.FromArgb(23, 65, 47),
				Font = new Font("Segoe UI", 14F, FontStyle.Bold),
				ForeColor = Color.FromArgb(145, 230, 215),
				Location = new Point(20, 24),
				Size = new Size(70, 70),
				Text = "JC",
				TextAlign = ContentAlignment.MiddleCenter
			};
			using (GraphicsPath circle = new GraphicsPath())
			{
				circle.AddEllipse(0, 0, initials.Width, initials.Height);
				initials.Region = new Region(circle);
			}

			Label cardName = new Label
			{
				Font = new Font("Georgia", 14F, FontStyle.Bold),
				ForeColor = Color.FromArgb(30, 48, 40),
				Location = new Point(110, 18),
				Size = new Size(usableWidth - 130, 28),
				Text = "Jmae Casinginan"
			};
			Label role = new Label
			{
				Font = new Font("Georgia", 9F),
				ForeColor = Color.FromArgb(100, 120, 110),
				Location = new Point(110, 47),
				Size = new Size(usableWidth - 130, 20),
				Text = "Super Administrator"
			};
			Label verified = new Label
			{
				Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
				ForeColor = Color.Teal,
				Location = new Point(110, 70),
				Size = new Size(usableWidth - 130, 20),
				Text = "Verified Employee Session (jmaecasinginan@gmail.com)"
			};
			profileCard.Controls.Add(initials);
			profileCard.Controls.Add(cardName);
			profileCard.Controls.Add(role);
			profileCard.Controls.Add(verified);

			Label nameLabel = CreateSettingsLabel("FULL LEGAL NAME", 20, 225);
			TextBox name = CreateSettingsTextBox(20, 250);
			name.Text = "Jmae Casinginan";
			Label emailLabel = CreateSettingsLabel("OFFICIAL EMAIL", 20, 225);
			TextBox email = CreateSettingsTextBox(20, 250);
			email.Text = "jmaecasinginan@gmail.com";
			Panel bottomDivider = CreateSettingsDivider(20, 302);

			Control[] controls = { divider, profileCard, nameLabel, name, emailLabel, email, bottomDivider };
			foreach (Control control in controls)
			{
				_profileControls.Add(control);
				pnlSettingsDetail.Controls.Add(control);
			}
			pnlSettingsDetail.Resize += (s, e) => PositionProfileFields();
			PositionProfileFields();
		}

		private void PositionProfileFields()
		{
			if (_profileControls.Count == 0) return;
			int usableWidth = Math.Max(300, pnlSettingsDetail.ClientSize.Width - 40);
			int columnGap = 20;
			int columnWidth = (usableWidth - columnGap) / 2;

			_profileControls[0].Width = usableWidth;
			Panel card = _profileControls[1] as Panel;
			card.Width = usableWidth;
			for (int i = 2; i < _profileControls.Count - 1; i++)
			{
				int column = (i - 2) % 4 < 2 ? 0 : 1;
				Control control = _profileControls[i];
				control.Left = column == 0 ? 20 : 20 + columnWidth + columnGap;
				control.Width = columnWidth;
			}
			_profileControls[_profileControls.Count - 1].Width = usableWidth;
		}

		private void ShowSystemPreferences()
		{
			lblSettingsDetailTitle.Text = "System Preferences";
			lblSettingsDetailSubtitle.Text = "Default holding timelines and automated record archive policy";

			Control[] generalControls =
			{
				pnlSettingsDisplayDivider, txtSettingsDisplayName, lblSettingsDisplayName,
				lblSettingsTimezone, txtSettingsTimezone, lblSettingsBaseCurrency, txtSettingsBaseCurrency,
				lblSettingsDefaultLanguage, cmbSettingsDefaultLanguage, pnlSettingsBottomDivider
			};
			foreach (Control control in generalControls) control.Visible = false;
			foreach (Control control in _cemeteryInfoControls) control.Visible = false;
			foreach (Control control in _profileControls) control.Visible = false;
			foreach (Control control in _accountManagementControls) control.Visible = false;
			foreach (Control control in _notificationControls) control.Visible = false;
			pnlSettingsBottomDivider.Visible = false;

			if (_systemPreferenceControls.Count == 0)
				CreateSystemPreferenceControls();
			foreach (Control control in _systemPreferenceControls) control.Visible = true;
			btnSettingsCancel.Visible = true;
			btnSettingsSaveAll.Visible = true;
		}

		private void CreateSystemPreferenceControls()
		{
			Panel divider = CreateSettingsDivider(20, 90);
			Label holdLabel = CreateSettingsLabel("DEFAULT PLOT RESERVATION HOLD (DAYS)", 20, 105);
			Label archiveLabel = CreateSettingsLabel("PERPETUAL RECORD AUTO-ARCHIVE (YEARS)", 20, 105);
			TextBox holdField = CreateSettingsTextBox(20, 130);
			TextBox archiveField = CreateSettingsTextBox(20, 130);
			holdField.Text = "14";
			archiveField.Text = "50";
			Panel bottomDivider = CreateSettingsDivider(20, 205);

			_systemPreferenceFields = new[] { holdField, archiveField };
			_savedSystemPreferenceValues = new[] { "14", "50" };
			Control[] controls = { divider, holdLabel, holdField, archiveLabel, archiveField, bottomDivider };
			foreach (Control control in controls)
			{
				_systemPreferenceControls.Add(control);
				pnlSettingsDetail.Controls.Add(control);
			}

			void PositionControls()
			{
				int width = Math.Max(300, pnlSettingsDetail.ClientSize.Width - 40);
				int gap = 20;
				int columnWidth = (width - gap) / 2;
				divider.Width = width;
				bottomDivider.Width = width;
				holdLabel.Left = 20;
				holdLabel.Width = columnWidth;
				holdField.Left = 20;
				holdField.Width = columnWidth;
				archiveLabel.Left = 20 + columnWidth + gap;
				archiveLabel.Width = columnWidth;
				archiveField.Left = 20 + columnWidth + gap;
				archiveField.Width = columnWidth;
			}

			pnlSettingsDetail.Resize += (s, e) => PositionControls();
			PositionControls();
		}

		private void ShowNotifications()
		{
			lblSettingsDetailTitle.Text = "Notification Alerts";
			lblSettingsDetailSubtitle.Text = "Automated reminders for expiring reservations and maintenance status";

			Control[] generalControls =
			{
				pnlSettingsDisplayDivider, txtSettingsDisplayName, lblSettingsDisplayName,
				lblSettingsTimezone, txtSettingsTimezone, lblSettingsBaseCurrency, txtSettingsBaseCurrency,
				lblSettingsDefaultLanguage, cmbSettingsDefaultLanguage, pnlSettingsBottomDivider
			};
			foreach (Control control in generalControls) control.Visible = false;
			foreach (Control control in _cemeteryInfoControls) control.Visible = false;
			foreach (Control control in _profileControls) control.Visible = false;
			foreach (Control control in _accountManagementControls) control.Visible = false;
			foreach (Control control in _systemPreferenceControls) control.Visible = false;
			pnlSettingsBottomDivider.Visible = false;

			if (_notificationControls.Count == 0)
				CreateNotificationControls();
			foreach (Control control in _notificationControls) control.Visible = true;
			btnSettingsCancel.Visible = true;
			btnSettingsSaveAll.Visible = true;
		}

		private void CreateNotificationControls()
		{
			Panel divider = CreateSettingsDivider(20, 90);
			string[] titles =
			{
				"Expiring Reservation Email Alerts",
				"Groundskeeper SMS Dispatch",
				"Daily Cashier Collection Digest"
			};
			string[] descriptions =
			{
				"Notify admin desk 48 hours prior to reservation expiration",
				"Send automatic SMS to assigned staff upon work order creation",
				"Send end-of-day financial summary to administrator inbox at 6:00 PM"
			};
			_notificationOptions = new CheckBox[titles.Length];
			_savedNotificationOptions = new bool[titles.Length];

			List<Control> controls = new List<Control> { divider };
			for (int i = 0; i < titles.Length; i++)
			{
				int top = 106 + i * 88;
				Panel card = new Panel
				{
					BackColor = Color.White,
					Location = new Point(20, top),
					Size = new Size(500, 76)
				};
				Label title = new Label
				{
					Font = new Font("Segoe UI", 9F, FontStyle.Bold),
					ForeColor = Color.FromArgb(30, 48, 40),
					Location = new Point(20, 15),
					Size = new Size(400, 20),
					Text = titles[i]
				};
				Label description = new Label
				{
					Font = new Font("Segoe UI", 8.5F),
					ForeColor = Color.FromArgb(100, 120, 110),
					Location = new Point(20, 41),
					Size = new Size(450, 20),
					Text = descriptions[i]
				};
				CheckBox option = new CheckBox
				{
					Appearance = Appearance.Button,
					BackColor = Color.FromArgb(23, 65, 47),
					Checked = true,
					FlatStyle = FlatStyle.Flat,
					Font = new Font("Segoe UI", 12F, FontStyle.Bold),
					ForeColor = Color.White,
					Location = new Point(0, 0),
					Size = new Size(26, 26),
					Text = "✓",
					TextAlign = ContentAlignment.MiddleCenter
				};
				option.FlatAppearance.BorderSize = 0;
				option.CheckedChanged += (s, e) =>
				{
					option.Text = option.Checked ? "✓" : string.Empty;
					option.BackColor = option.Checked ? Color.FromArgb(23, 65, 47) : Color.White;
					option.ForeColor = option.Checked ? Color.White : Color.FromArgb(30, 48, 40);
				};
				_savedNotificationOptions[i] = true;
				_notificationOptions[i] = option;
				card.Controls.Add(title);
				card.Controls.Add(description);
				card.Controls.Add(option);
				controls.Add(card);
			}

			Panel bottomDivider = CreateSettingsDivider(20, 370);
			controls.Add(bottomDivider);
			foreach (Control control in controls)
			{
				_notificationControls.Add(control);
				pnlSettingsDetail.Controls.Add(control);
			}

			void PositionControls()
			{
				int width = Math.Max(300, pnlSettingsDetail.ClientSize.Width - 40);
				divider.Width = width;
				bottomDivider.Width = width;
				for (int i = 0; i < titles.Length; i++)
				{
					Panel card = _notificationControls[i + 1] as Panel;
					card.Width = width;
					card.Controls[0].Width = Math.Max(180, width - 80);
					card.Controls[1].Width = Math.Max(180, width - 80);
					CheckBox option = _notificationOptions[i];
					option.Location = new Point(width - option.Width - 20, 25);
				}
			}

			pnlSettingsDetail.Resize += (s, e) => PositionControls();
			PositionControls();
		}

		private void ShowAccountManagement()
		{
			lblSettingsDetailTitle.Text = "Authorized Employee Directory";
			lblSettingsDetailSubtitle.Text = "Employee-only access control; only active personnel listed below can sign in to TAHANAN.";

			Control[] generalControls =
			{
				pnlSettingsDisplayDivider, txtSettingsDisplayName, lblSettingsDisplayName,
				lblSettingsTimezone, txtSettingsTimezone, lblSettingsBaseCurrency, txtSettingsBaseCurrency,
				lblSettingsDefaultLanguage, cmbSettingsDefaultLanguage, pnlSettingsBottomDivider
			};
			foreach (Control control in generalControls) control.Visible = false;
			foreach (Control control in _cemeteryInfoControls) control.Visible = false;
			foreach (Control control in _profileControls) control.Visible = false;
			foreach (Control control in _notificationControls) control.Visible = false;
			foreach (Control control in _systemPreferenceControls) control.Visible = false;

			if (_accountManagementControls.Count == 0)
				CreateAccountManagementEmptyState();
			foreach (Control control in _accountManagementControls) control.Visible = true;
			btnSettingsCancel.Visible = true;
			btnSettingsSaveAll.Visible = true;
		}

		private void CreateAccountManagementEmptyState()
		{
			int usableWidth = Math.Max(300, pnlSettingsDetail.ClientSize.Width - 40);
			Panel divider = CreateSettingsDivider(20, 90);
			Label directoryStatus = new Label
			{
				Font = new Font("Segoe UI", 8.5F),
				ForeColor = Color.FromArgb(100, 120, 110),
				Location = new Point(20, 100),
				Size = new Size(usableWidth, 22),
				TextAlign = ContentAlignment.MiddleLeft
			};
			Label activeCount = new Label
			{
				Font = new Font("Segoe UI", 8F, FontStyle.Bold),
				ForeColor = Color.FromArgb(40, 88, 63),
				Location = new Point(usableWidth - 120, 100),
				Size = new Size(120, 22),
				TextAlign = ContentAlignment.MiddleRight
			};
			FlowLayoutPanel employeeList = new FlowLayoutPanel
			{
				AutoScroll = true,
				FlowDirection = FlowDirection.TopDown,
				Location = new Point(20, 122),
				Size = new Size(usableWidth, 43),
				WrapContents = false
			};

			Panel authorizePanel = new Panel
			{
				BackColor = Color.FromArgb(250, 248, 242),
				BorderStyle = BorderStyle.FixedSingle,
				Location = new Point(20, 165),
				Size = new Size(usableWidth, 180)
			};
			Label authorizeTitle = new Label
			{
				Font = new Font("Georgia", 12F, FontStyle.Bold),
				ForeColor = Color.FromArgb(30, 48, 40),
				Location = new Point(16, 12),
				Size = new Size(320, 25),
				Text = "♙  Authorize New Employee"
			};
			authorizePanel.Controls.Add(authorizeTitle);

			TextBox employeeId = AddAccountField(authorizePanel, "EMPLOYEE ID", "e.g. EMP-006", 16, 38);
			TextBox fullName = AddAccountField(authorizePanel, "FULL NAME", "e.g. Elena Mendoza", 16, 38);
			TextBox workEmail = AddAccountField(authorizePanel, "WORK EMAIL", "e.g. emendoza@tahanan.ph", 16, 38);
			TextBox department = AddAccountField(authorizePanel, "DEPARTMENT", "e.g. Land Registry Desk", 16, 91);
			ComboBox role = AddAccountRoleField(authorizePanel, 16, 91);
			TextBox passcode = AddAccountField(authorizePanel, "STAFF PASSCODE", "Enter a staff passcode", 16, 91, true);
			Button authorizeButton = new Button
			{
				BackColor = Color.FromArgb(23, 65, 47),
				Cursor = Cursors.Hand,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Segoe UI", 9F, FontStyle.Bold),
				ForeColor = Color.White,
				Size = new Size(190, 32),
				Text = "♙  Authorize Employee"
			};
			authorizeButton.FlatAppearance.BorderSize = 0;			authorizeButton.Click += (s, e) =>
			{
				string id = GetAccountFieldValue(employeeId);
				string name = GetAccountFieldValue(fullName);
				string email = GetAccountFieldValue(workEmail);
				string dept = GetAccountFieldValue(department);
				string secret = GetAccountFieldValue(passcode);
				if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name) ||
					string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dept) || string.IsNullOrWhiteSpace(secret))
				{
					MessageBox.Show("Complete all employee fields before authorizing.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}
				if (!email.Contains("@") || !email.Contains("."))
				{
					MessageBox.Show("Enter a valid work email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				try
				{
					_facade.AuthorizeEmployee(id, name, email, dept, role.SelectedItem.ToString(), secret);
					MessageBox.Show("Employee authorized successfully.", "Employee Authorized", MessageBoxButtons.OK, MessageBoxIcon.Information);
					employeeId.Clear();
					fullName.Clear();
					workEmail.Clear();
					department.Clear();
					passcode.Clear();
					role.SelectedIndex = 0;
					RefreshEmployeeDirectory(directoryStatus, activeCount, employeeList);
				}
				catch (Exception ex)
				{
					MessageBox.Show("Could not authorize employee: " + ex.Message, "Employee Authorization Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			};
			authorizePanel.Controls.Add(authorizeButton);

			Panel bottomDivider = CreateSettingsDivider(20, 350);
			Control[] controls = { divider, directoryStatus, activeCount, employeeList, authorizePanel, bottomDivider };
			foreach (Control control in controls)
			{
				_accountManagementControls.Add(control);
				pnlSettingsDetail.Controls.Add(control);
			}

			void PositionControls()
			{
				int width = Math.Max(300, pnlSettingsDetail.ClientSize.Width - 40);
				int gap = 14;
				divider.Width = width;
				directoryStatus.Width = Math.Max(120, width - 140);
				activeCount.Left = width - activeCount.Width + 20;
				activeCount.Width = 120;
				employeeList.Width = width;
				employeeList.PerformLayout();
				authorizePanel.Width = width;
				bottomDivider.Width = width;

				int fieldsWidth = Math.Max(120, authorizePanel.ClientSize.Width - 32);
				int columnWidth = (fieldsWidth - 2 * gap) / 3;
				PositionAccountField(employeeId, 16, columnWidth);
				PositionAccountField(fullName, 16 + columnWidth + gap, columnWidth);
				PositionAccountField(workEmail, 16 + (columnWidth + gap) * 2, columnWidth);
				PositionAccountField(department, 16, columnWidth);
				PositionAccountField(role, 16 + columnWidth + gap, columnWidth);
				PositionAccountField(passcode, 16 + (columnWidth + gap) * 2, columnWidth);
				authorizeButton.Location = new Point(authorizePanel.ClientSize.Width - authorizeButton.Width - 16, 142);
			}

			pnlSettingsDetail.Resize += (s, e) => PositionControls();
			PositionControls();
			RefreshEmployeeDirectory(directoryStatus, activeCount, employeeList);
		}

		private TextBox AddAccountField(Panel parent, string labelText, string placeholder, int left, int top, bool password = false)
		{
			Label label = CreateSettingsLabel(labelText, left, top);
			label.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
			TextBox field = CreateSettingsTextBox(left, top + 22);
			field.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
			field.Text = placeholder;
			field.Tag = placeholder;
			field.ForeColor = Color.FromArgb(145, 145, 145);
			field.Enter += (s, e) =>
			{
				if (field.Text == placeholder)
				{
					field.Clear();
					field.ForeColor = Color.FromArgb(30, 48, 40);
					if (password) field.UseSystemPasswordChar = true;
				}
			};
			field.Leave += (s, e) =>
			{
				if (string.IsNullOrWhiteSpace(field.Text))
				{
					field.UseSystemPasswordChar = false;
					field.Text = placeholder;
					field.ForeColor = Color.FromArgb(145, 145, 145);
				}
			};
			parent.Controls.Add(label);
			parent.Controls.Add(field);
			return field;
		}

		private string GetAccountFieldValue(TextBox field)
		{
			return field.Text == (string)field.Tag ? string.Empty : field.Text.Trim();
		}

		private void RefreshEmployeeDirectory(Label status, Label activeCount, FlowLayoutPanel employeeList)
		{
			employeeList.Controls.Clear();
			try
			{
				DataTable employees = _facade.LoadEmployeeDirectory();
				int activeEmployees = 0;
				foreach (DataRow employee in employees.Rows)
				{
					bool isActive = Convert.ToBoolean(employee["is_active"]);
					if (isActive) activeEmployees++;
					Panel row = new Panel
					{
						BackColor = Color.White,
						Margin = new Padding(0, 0, 0, 4),
						Size = new Size(Math.Max(280, employeeList.ClientSize.Width - 25), 40)
					};
					Label name = new Label
					{
						Font = new Font("Segoe UI", 9F, FontStyle.Bold),
						ForeColor = Color.FromArgb(30, 48, 40),
						Location = new Point(12, 2),
						Size = new Size(row.Width - 120, 18),
						Text = employee["employee_no"] + "   " + employee["full_name"]
					};
					Label details = new Label
					{
						Font = new Font("Segoe UI", 7.5F),
						ForeColor = Color.FromArgb(100, 120, 110),
						Location = new Point(12, 20),
						Size = new Size(row.Width - 120, 16),
						Text = string.Join(" · ", new[] { employee["role_name"].ToString(), employee["department"].ToString(), employee["email"].ToString() }.Where(value => !string.IsNullOrWhiteSpace(value)))
					};
					Label state = new Label
					{
						BackColor = isActive ? Color.FromArgb(213, 247, 232) : Color.FromArgb(255, 226, 230),
						Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
						ForeColor = isActive ? Color.FromArgb(20, 120, 85) : Color.FromArgb(160, 45, 70),
						Location = new Point(row.Width - 85, 8),
						Size = new Size(72, 24),
						Text = isActive ? "Active" : "Suspended",
						TextAlign = ContentAlignment.MiddleCenter
					};
					row.Controls.Add(name);
					row.Controls.Add(details);
					row.Controls.Add(state);
					employeeList.Controls.Add(row);
				}
				status.Text = employees.Rows.Count == 0 ? "No employee records found." : string.Empty;
				activeCount.Text = activeEmployees + " Active Staff";
			}
			catch (Exception)
			{
				status.Text = "Database unavailable. Connect to the employee database to view staff.";
				activeCount.Text = string.Empty;
			}
		}

		private ComboBox AddAccountRoleField(Panel parent, int left, int top)
		{
			Label label = CreateSettingsLabel("EMPLOYEE ROLE", left, top);
			label.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
			ComboBox role = new ComboBox
			{
				DropDownStyle = ComboBoxStyle.DropDownList,
				Font = new Font("Segoe UI", 9F, FontStyle.Regular),
				Location = new Point(left, top + 22),
				Size = new Size(200, 30)
			};
			role.Items.Add("Sanctuary Staff");
			role.SelectedIndex = 0;
			parent.Controls.Add(label);
			parent.Controls.Add(role);
			return role;
		}

		private void PositionAccountField(Control field, int left, int width)
		{
			field.Left = left;
			field.Width = width;
			Control label = field.Parent.Controls[field.Parent.Controls.IndexOf(field) - 1];
			label.Left = left;
			label.Width = width;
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
					if (grid == dgvBurialPlots)
					{
						colActions.DataPropertyName = string.Empty;
						colOccupant.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
						grid.RowTemplate.Height = 48;
					}
					if (grid == dgvFamiliesOwnership)
					{
						DataTable display = CreateFamiliesOwnershipDisplayTable(data);
						colFamilyID.DataPropertyName = "family_id";
						colFamilyName.DataPropertyName = "family_name";
						colRepresentative.DataPropertyName = "representative";
						colOwnedPlots.DataPropertyName = "owned_plots";
						colDeedStatus.DataPropertyName = "deed_status";
						colLegalDocuments.DataPropertyName = "legal_documents";
						colFamilyActions.DataPropertyName = string.Empty;
						grid.RowTemplate.Height = 65;
						grid.DataSource = display;
						return;
					}
					if (grid == dgvReservations)
					{
						colReservationID.DataPropertyName = data.Columns.Contains("reservation_code") ? "reservation_code" : data.Columns[0].ColumnName;
						colApplicantName.DataPropertyName = data.Columns.Contains("applicant_full_name") ? "applicant_full_name" : data.Columns.Contains("family_name") ? "family_name" : string.Empty;
						colReservedPlot.DataPropertyName = data.Columns.Contains("plot_code") ? "plot_code" : string.Empty;
						colReservedOn.DataPropertyName = data.Columns.Contains("reserved_date") ? "reserved_date" : string.Empty;
						colExpirationDate.DataPropertyName = data.Columns.Contains("expiry_date") ? "expiry_date" : (data.Columns.Contains("expiration_date") ? "expiration_date" : string.Empty);
						colReservationStatus.DataPropertyName = data.Columns.Contains("status") ? "status" : string.Empty;
						colReservationActions.DataPropertyName = string.Empty;
						grid.RowTemplate.Height = 65;
						grid.BackgroundColor = Color.FromArgb(250, 249, 245);
						grid.EnableHeadersVisualStyles = false;
						grid.DataSource = data;
						return;
					}
					int dataColIndex = 0;
					for (int i = 0; i < grid.Columns.Count && dataColIndex < data.Columns.Count; i++)
					{
						if (grid.Columns[i] is DataGridViewButtonColumn || (grid == dgvBurialPlots && grid.Columns[i] == colActions)) continue;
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
					var filters = new List<string>();
					if (grid == dgvBurialPlots)
					{
						if (_selectedPlotStatus != "All" && dt.Columns.Contains("current_status"))
							filters.Add("[current_status] = '" + _selectedPlotStatus.Replace("'", "''") + "'");
						if (dt.Columns.Contains("plot_code"))
							foreach (string hiddenCode in _hiddenBurialPlotCodes)
								filters.Add("[plot_code] <> '" + hiddenCode.Replace("'", "''") + "'");
					}

					if (!string.IsNullOrWhiteSpace(query))
					{
						string escapedQuery = query.Replace("'", "''");
						var searchFilters = new List<string>();
						foreach (DataColumn col in dt.Columns)
							searchFilters.Add($"CONVERT([{col.ColumnName}], 'System.String') LIKE '%{escapedQuery}%'");
						filters.Add("(" + string.Join(" OR ", searchFilters) + ")");
					}
					dt.DefaultView.RowFilter = string.Join(" AND ", filters);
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
