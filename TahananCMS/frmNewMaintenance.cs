using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class frmNewMaintenance : Form
    {
        public frmNewMaintenance()
        {
            InitializeComponent();
            cmbPlotID.DataSource = DbHelper.GetTable("SELECT plot_id, plot_code FROM dbo.plots");
            cmbPlotID.DisplayMember = "plot_code";
            cmbPlotID.ValueMember = "plot_id";

            cmbSanctuary.DataSource = DbHelper.GetTable("SELECT section_id, section_name FROM dbo.cemetery_sections");
            cmbSanctuary.DisplayMember = "section_name";
            cmbSanctuary.ValueMember = "section_id";

            cmbWorkType.Items.AddRange(new object[] { "Landscaping", "Stone Cleaning", "Marker Repair", "Grave Digging", "General Grounds" });
            cmbWorkType.SelectedIndex = 0;

            cmbPriority.Items.AddRange(new object[] { "Low", "Medium", "High", "Urgent" });
            cmbPriority.SelectedIndex = 1;

            cmbAssigned.Items.AddRange(new object[] { "Grounds Crew A", "Grounds Crew B", "Kuya Ben (Caretaker)" });
            cmbAssigned.SelectedIndex = 0;

            btnCancelMaintenance.Click += (s, e) => this.Close();
            btnSaveMaintenance.Click += BtnSaveMaintenance_Click;
        }

        private void BtnSaveMaintenance_Click(object sender, EventArgs e)
        {
            string reqCode = "MNT-" + DateTime.Now.ToString("yyyyMMddHHmm");
            object pid = cmbPlotID.SelectedValue ?? (object)DBNull.Value;

            string sql = @"
                INSERT INTO dbo.maintenance_requests (request_code, plot_id, work_type_id, priority_id, maintenance_status_id, request_description, remarks)
                VALUES (
                    @code, @pid,
                    ISNULL((SELECT TOP 1 work_type_id FROM dbo.maintenance_work_types WHERE work_type_name = @wt), 1),
                    ISNULL((SELECT TOP 1 priority_id FROM dbo.maintenance_priorities WHERE priority_name = @prio), 2),
                    (SELECT TOP 1 maintenance_status_id FROM dbo.maintenance_statuses WHERE status_name = 'Pending Dispatch'),
                    @desc, @staff
                )";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@code", reqCode),
                new SqlParameter("@pid", pid),
                new SqlParameter("@wt", cmbWorkType.Text),
                new SqlParameter("@prio", cmbPriority.Text),
                new SqlParameter("@desc", string.IsNullOrWhiteSpace(txtInstruction.Text) ? "Routine maintenance" : txtInstruction.Text.Trim()),
                new SqlParameter("@staff", cmbAssigned.Text));

            MessageBox.Show($"Maintenance work order {reqCode} dispatched!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
