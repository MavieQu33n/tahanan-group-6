using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class frmAddReservation : Form
    {
        public frmAddReservation()
        {
            InitializeComponent();
            cmbHold.Items.AddRange(new object[] { "7 Days", "14 Days", "30 Days", "90 Days" });
            cmbHold.SelectedIndex = 1;

            LoadAvailablePlots();

            cmbPlot.SelectedIndexChanged += (s, e) =>
            {
                if (cmbPlot.SelectedValue != null && int.TryParse(cmbPlot.SelectedValue.ToString(), out int pid))
                {
                    object price = DbHelper.ExecuteScalar("SELECT official_price FROM dbo.plots WHERE plot_id = @pid", new SqlParameter("@pid", pid));
                    if (price != null) numTotalPlotCost.Value = Convert.ToDecimal(price);
                }
            };

            btnCancelRes.Click += (s, e) => this.Close();
            btnSaveRes.Click += BtnSaveRes_Click;
        }

        private void LoadAvailablePlots()
        {
            DataTable dt = DbHelper.GetTable(@"
                SELECT p.plot_id, CONCAT(p.plot_code, ' - ', s.section_name) AS display_text
                FROM dbo.plots p
                INNER JOIN dbo.cemetery_sections s ON p.section_id = s.section_id
                INNER JOIN dbo.plot_statuses ps ON p.plot_status_id = ps.plot_status_id
                WHERE ps.status_name = 'Available'");
            cmbPlot.DataSource = dt;
            cmbPlot.DisplayMember = "display_text";
            cmbPlot.ValueMember = "plot_id";

            if (dt.Rows.Count > 0)
            {
                object price = DbHelper.ExecuteScalar("SELECT official_price FROM dbo.plots WHERE plot_id = @pid", new SqlParameter("@pid", dt.Rows[0]["plot_id"]));
                if (price != null) numTotalPlotCost.Value = Convert.ToDecimal(price);
            }
        }

        private void BtnSaveRes_Click(object sender, EventArgs e)
        {
            if (cmbPlot.SelectedValue == null || string.IsNullOrWhiteSpace(txtApplicantName.Text))
            {
                MessageBox.Show("Select an available plot and enter the applicant's full name.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int plotId = Convert.ToInt32(cmbPlot.SelectedValue);
            int.TryParse(new string(cmbHold.Text.Where(char.IsDigit).ToArray()), out int days);
            if (days <= 0) days = 14;

            string resCode = "RES-" + DateTime.Now.ToString("yyyyMMddHHmm");

            string sql = @"
                INSERT INTO dbo.reservations (reservation_code, plot_id, applicant_full_name, contact_phone, email, expiration_date, holding_period_days, quoted_plot_price, initial_deposit_required, reservation_status_id, applicant_remarks)
                VALUES (@code, @pid, @name, @phone, @email, DATEADD(DAY, @days, GETDATE()), @days, @total, @dep,
                        (SELECT TOP 1 reservation_status_id FROM dbo.reservation_statuses WHERE status_name = 'Pending'), @notes);
                UPDATE dbo.plots SET plot_status_id = (SELECT TOP 1 plot_status_id FROM dbo.plot_statuses WHERE status_name = 'Reserved') WHERE plot_id = @pid;";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@code", resCode),
                new SqlParameter("@pid", plotId),
                new SqlParameter("@name", txtApplicantName.Text.Trim()),
                new SqlParameter("@phone", txtContact.Text.Trim()),
                new SqlParameter("@email", txtEmail.Text.Trim()),
                new SqlParameter("@days", days),
                new SqlParameter("@total", numTotalPlotCost.Value),
                new SqlParameter("@dep", numDepositAmount.Value),
                new SqlParameter("@notes", txtResNotes.Text.Trim()));

            MessageBox.Show($"Reservation {resCode} confirmed! Plot status updated to Reserved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
