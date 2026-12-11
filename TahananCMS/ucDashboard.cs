using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class ucDashboard : UserControl
    {
        private Timer clockTimer = new Timer();

        public ucDashboard()
        {
            InitializeComponent();

            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) =>
            {
                lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
                lblTime.Text = DateTime.Now.ToString("h:mm:ss tt");
            };
            clockTimer.Start();

            txtSearchLog.TextChanged += (s, e) => LoadDashboardData(txtSearchLog.Text.Trim());
            LoadDashboardData();
        }

        public void LoadDashboardData(string search = "")
        {
            try
            {
                DataTable dtSum = DbHelper.GetTable("SELECT * FROM dbo.vw_dashboard_summary");
                if (dtSum.Rows.Count > 0)
                {
                    lblTotalPlots.Text = Convert.ToInt32(dtSum.Rows[0]["total_plots"]).ToString("D2");
                    lblOccupiedPlots.Text = Convert.ToInt32(dtSum.Rows[0]["occupied_plots"]).ToString("D2");
                    lblTotalReservations.Text = Convert.ToInt32(dtSum.Rows[0]["active_reservations"]).ToString("D2");
                }

                object transCount = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.payments WHERE MONTH(payment_date) = MONTH(GETDATE())");
                lblRecentTrans.Text = Convert.ToInt32(transCount ?? 0).ToString("D2");

                string logSql = @"
                    SELECT TOP 20 
                        FORMAT(p.created_at, 'MMM dd, yyyy') AS [Date],
                        p.plot_code AS [Plot / Record],
                        c.classification_name AS [Type],
                        ps.status_name AS [Status]
                    FROM dbo.plots p
                    INNER JOIN dbo.plot_classifications c ON p.classification_id = c.classification_id
                    INNER JOIN dbo.plot_statuses ps ON p.plot_status_id = ps.plot_status_id
                    WHERE p.plot_code LIKE @q OR c.classification_name LIKE @q
                    ORDER BY p.created_at DESC";

                dgvRecentRecords.DataSource = DbHelper.GetTable(logSql, new SqlParameter("@q", "%" + search + "%"));
            }
            catch { }
        }
    }
}
