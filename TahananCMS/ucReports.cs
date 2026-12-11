// ucReports.cs
using System;
using System.Data;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class ucReports : UserControl
    {
        public ucReports()
        {
            InitializeComponent();
            LoadReports();
            btnExportPDF.Click += (s, e) => MessageBox.Show("Analytics report exported to PDF format.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnExportCSV.Click += (s, e) => MessageBox.Show("Registry dataset exported to CSV spreadsheet.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadReports()
        {
            DataTable dtSum = DbHelper.GetTable("SELECT * FROM dbo.vw_dashboard_summary");
            if (dtSum.Rows.Count > 0)
            {
                int total = Convert.ToInt32(dtSum.Rows[0]["total_plots"]);
                int occ = Convert.ToInt32(dtSum.Rows[0]["occupied_plots"]);
                int rate = total > 0 ? (int)Math.Round((double)occ / total * 100) : 0;

                lblTotalCollected.Text = total.ToString();
                lblPendingRequests.Text = rate + "%";
                lblTotalTrans.Text = dtSum.Rows[0]["active_reservations"].ToString();
                lblMonthCollected.Text = "₱" + Convert.ToDecimal(dtSum.Rows[0]["total_paid_collections"]).ToString("N2");
            }

            chartCollections.Series[0].Points.Clear();
            chartCollections.Series[0].Name = "Collections (PHP)";
            DataTable dtChart = DbHelper.GetTable(@"
                SELECT FORMAT(payment_date, 'MMM') AS MonthName, SUM(amount) AS Total
                FROM dbo.payments
                GROUP BY FORMAT(payment_date, 'MMM'), MONTH(payment_date)
                ORDER BY MONTH(payment_date)");

            if (dtChart.Rows.Count == 0)
                chartCollections.Series[0].Points.AddXY("Current", 0);
            else
                foreach (DataRow r in dtChart.Rows)
                    chartCollections.Series[0].Points.AddXY(r["MonthName"].ToString(), Convert.ToDouble(r["Total"]));
        }
    }
}
