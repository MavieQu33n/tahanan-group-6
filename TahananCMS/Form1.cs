using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;

namespace TahananCMS
{
    public partial class Form1 : Form
    {
        private string userRole;
        private string userEmail;
        private Panel contentPanel;

        public Form1() : this("ADMIN", "admin@tahanan.local")
        {
        }

        public Form1(string role, string email)
        {
            InitializeComponent();
            userRole = role;
            userEmail = email;

            this.DoubleBuffered = true;
            this.WindowState = FormWindowState.Maximized;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            EnsureContentPanel();
            SetupAndWireSidebar();

            btnDashboard.Checked = true;
            LoadPage(new ucDashboard(), "— DASHBOARD OVERVIEW", userRole == "ADMIN" ? "Welcome, Admin" : "Welcome, Staff", "A thoughtful overview of your cemetery records and daily activity.");
        }

        private void EnsureContentPanel()
        {
            if (contentPanel != null) return;

            Control existing = GetAllControls(this)
                .Where(c => (c is Panel || c is Guna2Panel) && c.Left >= 180 && c.Top >= 80 && c.Width > 500)
                .OrderByDescending(c => c.Width * c.Height)
                .FirstOrDefault();

            if (existing is Panel p)
            {
                contentPanel = p;
            }
            else
            {
                int sidebarW = btnDashboard.Parent != null ? btnDashboard.Parent.Width : 230;
                int headerH = lblPageDesc.Parent != null ? lblPageDesc.Parent.Bottom : 120;

                contentPanel = new Panel
                {
                    Name = "contentPanel",
                    Location = new Point(sidebarW, headerH),
                    Size = new Size(this.ClientSize.Width - sidebarW, this.ClientSize.Height - headerH),
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                    BackColor = Color.FromArgb(245, 243, 236),
                    AutoScroll = true
                };
                this.Controls.Add(contentPanel);
            }
            contentPanel.BringToFront();
        }

        private void SetupAndWireSidebar()
        {
            foreach (Control c in GetAllControls(this))
            {
                if (c is Label lbl)
                {
                    lbl.UseMnemonic = false;
                }
                else if (c is Guna2Button btn)
                {
                    if (!string.IsNullOrEmpty(btn.Text) && btn.Text.Contains("&") && !btn.Text.Contains("&&"))
                        btn.Text = btn.Text.Replace("&", "&&");

                    string txt = btn.Text;

                    btn.Cursor = Cursors.Hand;
                    btn.TextAlign = HorizontalAlignment.Left;
                    btn.TextOffset = new Point(22, 0);
                    btn.BorderRadius = 0;
                    if (btn.Parent != null)
                    {
                        btn.Left = 0;
                        btn.Width = btn.Parent.Width;
                    }

                    if (!txt.Contains("Sign Out"))
                    {
                        btn.ButtonMode = ButtonMode.RadioButton;
                        btn.CheckedState.FillColor = Color.FromArgb(46, 88, 66);
                        btn.CheckedState.ForeColor = Color.White;
                    }

                    if (txt.Contains("Dashboard"))
                        btn.Click += (s, e) => LoadPage(new ucDashboard(), "— DASHBOARD OVERVIEW", userRole == "ADMIN" ? "Welcome, Admin" : "Welcome, Staff", "A thoughtful overview of your cemetery records and daily activity.");
                    else if (txt.Contains("Burial Plots"))
                        btn.Click += (s, e) => LoadPage(new ucBurialPlots(), "— CEMETERY REGISTRY", "Burial Plots", "Manage cemetery lot records, track availability, and monitor plot assignments.");
                    else if (txt.Contains("Grave Classification"))
                        btn.Click += (s, e) => LoadPage(new ucGraveClassification(), "— PLOT SPECIFICATIONS", "Grave Classification", "Define plot types, dimensions, capacities, and base pricing tiers.");
                    else if (txt.Contains("Reservations"))
                        btn.Click += (s, e) => LoadPage(new ucReservations(), "— BOOKING & DEEDS", "Reservations", "Track client plot reservations, holding periods, and deed confirmations.");
                    else if (txt.Contains("Families"))
                        btn.Click += (s, e) => LoadPage(new ucFamiliesOwnership(), "— CLIENT REGISTRY", "Families & Ownership", "Manage registered family accounts, land title deeds, and linked plots.");
                    else if (txt.Contains("Maintenance"))
                        btn.Click += (s, e) => LoadPage(new ucMaintenanceRequests(), "— GROUNDSKEEPING", "Maintenance Requests", "Schedule and monitor lawn care, monument cleaning, and repair orders.");
                    else if (txt.Contains("Payments"))
                        btn.Click += (s, e) => LoadPage(new ucPaymentsTransactions(), "— FINANCIAL LEDGER", "Payments & Transactions", "Record official receipts, reservation deposits, and installment balances.");
                    else if (txt.Contains("Reports"))
                        btn.Click += (s, e) => LoadPage(new ucReports(), "— ANALYTICS & AUDIT", "Reports & Analytics", "Generate occupancy summaries, monthly collection trends, and export logs.");
                    else if (txt.Contains("Settings"))
                    {
                        if (userRole == "STAFF") btn.Visible = false;
                        btn.Click += (s, e) => LoadPage(new ucSettings(), "— SYSTEM CONFIGURATION", "Settings", "Manage employee portal credentials and sanctuary policy defaults.");
                    }
                    else if (txt.Contains("Sign Out"))
                    {
                        btn.Click += (s, e) =>
                        {
                            if (MessageBox.Show("Are you sure you want to sign out?", "Confirm Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                new frmLogin().Show();
                                this.Close();
                            }
                        };
                    }
                }
            }
        }

        private IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                yield return c;
                foreach (Control child in GetAllControls(c))
                    yield return child;
            }
        }

        private void LoadPage(UserControl page, string category, string title, string desc)
        {
            lblCategory.Text = category;
            lblPageTitle.Text = title;
            lblPageDesc.Text = desc;

            EnsureContentPanel();
            contentPanel.SuspendLayout();
            contentPanel.Controls.Clear();

            int maxRight = 0, maxBottom = 0;
            foreach (Control child in page.Controls)
            {
                if (child.Visible)
                {
                    if (child.Right > maxRight) maxRight = child.Right;
                    if (child.Bottom > maxBottom) maxBottom = child.Bottom;
                }
            }

            int targetW = contentPanel.ClientSize.Width;
            int targetH = contentPanel.ClientSize.Height;

            if (maxRight > 100 && targetW > 100)
            {
                float ratioX = (float)targetW / (maxRight + 24);
                float ratioY = (maxBottom > targetH) ? (float)targetH / (maxBottom + 24) : 1.0f;
                float ratio = Math.Min(ratioX, ratioY);
                if (Math.Abs(ratio - 1.0f) > 0.01f)
                {
                    page.Scale(new SizeF(ratio, ratio));
                }
            }

            page.Location = new Point(0, 0);
            page.Size = new Size(targetW, Math.Max(targetH, maxBottom + 20));

            ApplyGlobalPolish(page);

            contentPanel.Controls.Add(page);
            page.BringToFront();
            contentPanel.ResumeLayout(true);
        }

        private void ApplyGlobalPolish(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.UseMnemonic = false;
                }
                else if (!string.IsNullOrEmpty(c.Text) && c.Text.Contains("&") && !c.Text.Contains("&&"))
                {
                    c.Text = c.Text.Replace("&", "&&");
                }

                if (c is Guna2Button || c is Button || c is LinkLabel || c is Guna2ComboBox || c is Guna2ToggleSwitch)
                {
                    c.Cursor = Cursors.Hand;
                }

                if (c is Guna2Panel gp && gp.Dock != DockStyle.Fill)
                {
                    gp.BorderRadius = 12;
                    if (gp.FillColor == Color.White)
                    {
                        gp.BorderColor = Color.FromArgb(218, 214, 204);
                        gp.BorderThickness = 1;
                    }
                }
                else if (c is DataGridView || c is FlowLayoutPanel)
                {
                    if (c is Guna2DataGridView dgv)
                    {
                        dgv.BorderStyle = BorderStyle.None;
                        dgv.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
                        dgv.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                    RoundControl(c, 12);
                }

                if (c.HasChildren) ApplyGlobalPolish(c);
            }
        }

        private void RoundControl(Control ctrl, int radius)
        {
            if (ctrl.Width <= 10 || ctrl.Height <= 10) return;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(ctrl.Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(ctrl.Width - radius, ctrl.Height - radius, radius, radius, 0, 90);
                path.AddArc(0, ctrl.Height - radius, radius, radius, 90, 90);
                path.CloseAllFigures();
                ctrl.Region?.Dispose();
                ctrl.Region = new Region(path);
            }
        }
    }
}
