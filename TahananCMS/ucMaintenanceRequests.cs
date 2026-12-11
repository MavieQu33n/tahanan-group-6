using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class ucMaintenanceRequests : UserControl
    {
        public ucMaintenanceRequests()
        {
            InitializeComponent();
            cmbMaintStatus.Items.AddRange(new object[] { "All", "Pending Dispatch", "In Progress", "Completed" });
            cmbMaintStatus.SelectedIndex = 0;

            btnNewRequest.Click += (s, e) =>
            {
                using (frmNewMaintenance modal = new frmNewMaintenance())
                {
                    if (modal.ShowDialog() == DialogResult.OK) LoadMaintenance();
                }
            };
            txtSearchMaint.TextChanged += (s, e) => LoadMaintenance();
            cmbMaintStatus.SelectedIndexChanged += (s, e) => LoadMaintenance();
            LoadMaintenance();
        }

        public void LoadMaintenance()
        {
            lblTotalRequests.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.maintenance_requests").ToString();
            lblPendingRequests.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.maintenance_requests mr JOIN dbo.maintenance_statuses ms ON mr.maintenance_status_id=ms.maintenance_status_id WHERE ms.status_name='Pending Dispatch'").ToString();
            lblInProgressRequests.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.maintenance_requests mr JOIN dbo.maintenance_statuses ms ON mr.maintenance_status_id=ms.maintenance_status_id WHERE ms.status_name='In Progress'").ToString();
            lblCompletedRequests.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.maintenance_requests mr JOIN dbo.maintenance_statuses ms ON mr.maintenance_status_id=ms.maintenance_status_id WHERE ms.status_name='Completed'").ToString();

            string status = cmbMaintStatus.SelectedItem?.ToString() ?? "All";
            string sql = @"
                SELECT mr.request_code AS [Request ID],
                       ISNULL(p.plot_code, 'General Grounds') AS [Plot ID],
                       wt.work_type_name AS [Work Type],
                       mp.priority_name AS [Priority],
                       ms.status_name AS [Status],
                       ISNULL(mr.remarks, 'Unassigned') AS [Assigned Staff],
                       FORMAT(mr.date_requested, 'MMM dd, yyyy') AS [Date Requested]
                FROM dbo.maintenance_requests mr
                LEFT JOIN dbo.plots p ON mr.plot_id = p.plot_id
                INNER JOIN dbo.maintenance_work_types wt ON mr.work_type_id = wt.work_type_id
                INNER JOIN dbo.maintenance_priorities mp ON mr.priority_id = mp.priority_id
                INNER JOIN dbo.maintenance_statuses ms ON mr.maintenance_status_id = ms.maintenance_status_id
                WHERE (@st = 'All' OR ms.status_name = @st)
                  AND (mr.request_code LIKE @q OR ISNULL(p.plot_code,'') LIKE @q OR wt.work_type_name LIKE @q)
                ORDER BY mr.date_requested DESC";

            guna2DataGridView1.DataSource = DbHelper.GetTable(sql,
                new SqlParameter("@st", status),
                new SqlParameter("@q", "%" + txtSearchMaint.Text.Trim() + "%"));
        }
    }
}
