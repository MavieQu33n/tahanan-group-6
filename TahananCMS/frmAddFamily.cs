using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class frmAddFamily : Form
    {
        public frmAddFamily()
        {
            InitializeComponent();
            btnCancelFam.Click += (s, e) => this.Close();
            btnSaveFam.Click += BtnSaveFam_Click;
        }

        private void BtnSaveFam_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEstateName.Text) || string.IsNullOrWhiteSpace(txtPrimaryRep.Text))
            {
                MessageBox.Show("Estate Name and Primary Representative are required.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string famCode = "FAM-" + DateTime.Now.ToString("yyyyMMddHHmm");
            string sql = @"
                INSERT INTO dbo.families (family_code, family_name, email, phone, address_line, notes)
                VALUES (@code, @estate, @email, @phone, @addr, @notes);
                DECLARE @fid INT = SCOPE_IDENTITY();
                INSERT INTO dbo.family_members (family_id, first_name, last_name, phone, email, is_primary_representative, is_deed_signatory)
                VALUES (@fid, @rep, '', @phone, @email, 1, 1);";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@code", famCode),
                new SqlParameter("@estate", txtEstateName.Text.Trim()),
                new SqlParameter("@email", txtFamEmail.Text.Trim()),
                new SqlParameter("@phone", txtFamContact.Text.Trim()),
                new SqlParameter("@addr", txtFamAddress.Text.Trim()),
                new SqlParameter("@notes", txtFamNotes.Text.Trim()),
                new SqlParameter("@rep", txtPrimaryRep.Text.Trim()));

            if (!string.IsNullOrWhiteSpace(txtLinkPlot.Text))
            {
                string plotCode = txtLinkPlot.Text.Split(',')[0].Trim();
                DbHelper.ExecuteNonQuery(@"
                    IF EXISTS (SELECT 1 FROM dbo.plots WHERE plot_code = @pcode)
                    BEGIN
                        INSERT INTO dbo.plot_ownership (plot_id, family_id, ownership_start_date, ownership_status)
                        VALUES ((SELECT TOP 1 plot_id FROM dbo.plots WHERE plot_code = @pcode),
                                (SELECT TOP 1 family_id FROM dbo.families WHERE family_code = @fcode),
                                GETDATE(), 'Active');
                        UPDATE dbo.plots SET plot_status_id = (SELECT TOP 1 plot_status_id FROM dbo.plot_statuses WHERE status_name = 'Occupied') WHERE plot_code = @pcode;
                    END",
                    new SqlParameter("@pcode", plotCode),
                    new SqlParameter("@fcode", famCode));
            }

            MessageBox.Show("Family dossier registered!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
