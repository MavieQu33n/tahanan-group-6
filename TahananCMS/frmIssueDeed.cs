using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class frmIssueDeed : Form
    {
        public frmIssueDeed()
        {
            InitializeComponent();
            DataTable dt = DbHelper.GetTable("SELECT family_id, CONCAT(family_code, ' - ', family_name) AS label FROM dbo.families");
            cmbDeedStatus.DataSource = dt;
            cmbDeedStatus.DisplayMember = "label";
            cmbDeedStatus.ValueMember = "family_id";

            btnCancelFam.Click += (s, e) => this.Close();
            btnSaveFam.Click += BtnSaveFam_Click;
        }

        private void BtnSaveFam_Click(object sender, EventArgs e)
        {
            if (cmbDeedStatus.SelectedValue == null) return;
            int fid = Convert.ToInt32(cmbDeedStatus.SelectedValue);
            string deedRef = "DEED-PH-" + DateTime.Now.ToString("yyyyMMddHHmm");

            int rows = DbHelper.ExecuteNonQuery("UPDATE dbo.plot_ownership SET deed_reference = @deed WHERE family_id = @fid",
                new SqlParameter("@deed", deedRef),
                new SqlParameter("@fid", fid));

            if (rows == 0)
            {
                DbHelper.ExecuteNonQuery(@"
                    DECLARE @pid INT = (SELECT TOP 1 plot_id FROM dbo.plots);
                    IF @pid IS NOT NULL
                        INSERT INTO dbo.plot_ownership (plot_id, family_id, ownership_start_date, deed_reference, ownership_status)
                        VALUES (@pid, @fid, GETDATE(), @deed, 'Active');",
                    new SqlParameter("@fid", fid),
                    new SqlParameter("@deed", deedRef));
            }

            MessageBox.Show($"Official Philippine Deed of Sale ({deedRef}) issued!", "Deed Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
