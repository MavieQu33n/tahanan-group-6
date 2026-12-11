using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class ucBurialPlots : UserControl
    {
        public ucBurialPlots()
        {
            InitializeComponent();
            LoadFilters();
            WireEvents();
            LoadPlots();
        }

        private void WireEvents()
        {
            btnAddPlot.Click += (s, e) =>
            {
                using (frmBurialPlot modal = new frmBurialPlot())
                {
                    if (modal.ShowDialog() == DialogResult.OK)
                    {
                        LoadFilters();
                        LoadPlots();
                    }
                }
            };

            txtSearchPlot.TextChanged += (s, e) => LoadPlots();
            cmbStatusFilter.SelectedIndexChanged += (s, e) => LoadPlots();
            cmbSectionFilter.SelectedIndexChanged += (s, e) => LoadPlots();

            btnAllStatus.Click += (s, e) => cmbStatusFilter.SelectedItem = "All";
            btnAvailable.Click += (s, e) => cmbStatusFilter.SelectedItem = "Available";
            btnOccupied.Click += (s, e) => cmbStatusFilter.SelectedItem = "Occupied";
            btnReserved.Click += (s, e) => cmbStatusFilter.SelectedItem = "Reserved";
        }

        private void LoadFilters()
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Available", "Occupied", "Reserved" });
            cmbStatusFilter.SelectedIndex = 0;

            cmbSectionFilter.Items.Clear();
            cmbSectionFilter.Items.Add("All Sections");
            DataTable dtSec = DbHelper.GetTable("SELECT section_name FROM dbo.cemetery_sections WHERE is_active = 1");
            foreach (DataRow r in dtSec.Rows) cmbSectionFilter.Items.Add(r["section_name"].ToString());
            cmbSectionFilter.SelectedIndex = 0;
        }

        public void LoadPlots()
        {
            DataTable dtSum = DbHelper.GetTable("SELECT * FROM dbo.vw_dashboard_summary");
            if (dtSum.Rows.Count > 0)
            {
                lblAllPlots.Text = dtSum.Rows[0]["total_plots"].ToString();
                lblAvailPlots.Text = dtSum.Rows[0]["available_plots"].ToString();
                lblOccPlots.Text = dtSum.Rows[0]["occupied_plots"].ToString();
                lblResPlots.Text = dtSum.Rows[0]["reserved_plots"].ToString();

                btnAllStatus.Text = $"All • {lblAllPlots.Text}";
                btnAvailable.Text = $"Available • {lblAvailPlots.Text}";
                btnOccupied.Text = $"Occupied • {lblOccPlots.Text}";
                btnReserved.Text = $"Reserved • {lblResPlots.Text}";
            }

            string status = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
            string section = cmbSectionFilter.SelectedItem?.ToString() ?? "All Sections";
            string search = txtSearchPlot.Text.Trim();

            string sql = @"
                SELECT 
                    v.plot_code AS [Plot ID],
                    CONCAT(v.section_name, ' (', ISNULL(v.grid_position, '-'), ')') AS [Section & Grid],
                    v.classification_name AS [Plot Type],
                    v.current_status AS [Status],
                    ISNULL(o.family_name, '—') AS [Occupant / Owner],
                    FORMAT(p.official_price, 'N2') AS [Price (PHP)]
                FROM dbo.vw_plot_inventory v
                INNER JOIN dbo.plots p ON v.plot_id = p.plot_id
                LEFT JOIN dbo.vw_active_plot_ownership o ON o.plot_code = v.plot_code
                WHERE (@status = 'All' OR v.current_status = @status)
                  AND (@section = 'All Sections' OR v.section_name = @section)
                  AND (v.plot_code LIKE @q OR ISNULL(o.family_name,'') LIKE @q)";

            dgvBurialPlots.DataSource = DbHelper.GetTable(sql,
                new SqlParameter("@status", status),
                new SqlParameter("@section", section),
                new SqlParameter("@q", "%" + search + "%"));
        }
    }
}
