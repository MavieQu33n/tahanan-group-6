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

            int targetW = contentPanel.ClientSize.Width;
            int targetH = contentPanel.ClientSize.Height;

            if (page is ucSettings)
            {
                contentPanel.AutoScroll = false;
                foreach (Control child in page.Controls)
                {
                    if (child is Guna2TabControl tc)
                    {
                        tc.Location = new Point(16, 16);
                        tc.Size = new Size(targetW - 36, targetH - 32);

                        int innerW = tc.Width - tc.TabButtonSize.Width - 28;
                        int innerH = tc.Height - 24;

                        foreach (TabPage tp in tc.TabPages)
                        {
                            foreach (Control item in tp.Controls)
                            {
                                if (item is Guna2Button btn && (btn.Text.Contains("Save") || btn.Text.Contains("Cancel")))
                                {
                                    btn.Top = innerH - btn.Height - 16;
                                    btn.Left = btn.Text.Contains("Save") ? innerW - btn.Width - 16 : innerW - btn.Width - 165;
                                }
                                else if (item is Guna2Separator sep)
                                    sep.Width = innerW - sep.Left - 16;
                                else if (item is Label lbl && lbl.Text.Length > 35)
                                {
                                    lbl.AutoSize = false;
                                    lbl.Width = innerW - lbl.Left - 16;
                                    lbl.Height = 46;
                                }
                                else if (item is Label rLbl && rLbl.Left > 500)
                                    rLbl.Left = innerW - rLbl.Width - 16;
                                else if (item is Guna2TextBox tb && tb.Right > innerW - 16)
                                    tb.Width = innerW - tb.Left - 16;
                            }
                        }
                    }
                }
                page.Location = new Point(0, 0);
                page.Size = new Size(targetW, targetH);
            }
            else if (page is ucReports || page is ucDashboard || page is ucGraveClassification)
            {
                // Dili i-scale ang Reports, Dashboard, ug Grave Classification para crisp ug dili maputol ang text
                contentPanel.AutoScroll = true;
                int maxRight = 0, maxBottom = 0;
                foreach (Control child in page.Controls)
                {
                    if (child.Visible)
                    {
                        if (child.Right > maxRight) maxRight = child.Right;
                        if (child.Bottom > maxBottom) maxBottom = child.Bottom;
                    }
                }
                page.Location = new Point(0, 0);
                page.Size = new Size(Math.Max(targetW - 20, maxRight + 16), Math.Max(targetH, maxBottom + 20));
            }
            else
            {
                // Proportional fit para sa 4-card pages (Burial Plots, Reservations, Families, Maintenance, Payments)
                contentPanel.AutoScroll = true;
                int maxRight = 0, maxBottom = 0;
                foreach (Control child in GetAllControls(page))
                {
                    if (child != page && child.Dock == DockStyle.None && child.Visible)
                    {
                        Point pt = page.PointToClient(child.Parent.PointToScreen(child.Location));
                        if (pt.X + child.Width > maxRight) maxRight = pt.X + child.Width;
                        if (pt.Y + child.Height > maxBottom) maxBottom = pt.Y + child.Height;
                    }
                }

                if (maxRight > 100 && targetW > 100)
                {
                    float ratioX = (float)(targetW - 20) / maxRight;
                    float ratioY = (maxBottom > targetH) ? (float)(targetH - 20) / maxBottom : 1.0f;
                    float ratio = Math.Min(ratioX, ratioY);
                    if (Math.Abs(ratio - 1.0f) > 0.01f)
                    {
                        page.Scale(new SizeF(ratio, ratio));
                    }
                }

                page.Location = new Point(0, 0);
                page.Size = new Size(targetW, Math.Max(targetH, maxBottom + 20));
            }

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
