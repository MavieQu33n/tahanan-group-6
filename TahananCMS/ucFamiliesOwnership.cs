using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class ucFamiliesOwnership : UserControl
    {
        public ucFamiliesOwnership()
        {
            InitializeComponent();
            cmbDeedStatus.Items.AddRange(new object[] { "All", "Active", "Verified" });
            cmbDeedStatus.SelectedIndex = 0;

            btnAddFamily.Click += (s, e) =>
            {
                using (frmAddFamily modal = new frmAddFamily())
                {
                    if (modal.ShowDialog() == DialogResult.OK) LoadFamilies();
                }
            };
            btnIssueDee.Click += (s, e) =>
            {
                using (frmIssueDeed modal = new frmIssueDeed())
                {
                    if (modal.ShowDialog() == DialogResult.OK) LoadFamilies();
                }
            };
            txtSearchFamily.TextChanged += (s, e) => LoadFamilies();
            LoadFamilies();
        }

        public void LoadFamilies()
        {
            lblTotalFamilies.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.families").ToString();
            lblDeedHolders.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.plot_ownership WHERE deed_reference IS NOT NULL AND deed_reference <> ''").ToString();
            lblLinkedPlots.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.plot_ownership WHERE ownership_status='Active'").ToString();
            lblLegalDeeds.Text = lblDeedHolders.Text;

            string sql = @"
                SELECT f.family_code AS [Family ID],
                       f.family_name AS [Family & Estate Name],
                       ISNULL(CONCAT(fm.first_name, ' ', fm.last_name), '—') AS [Primary Representative],
                       ISNULL(f.phone, '—') AS [Contact],
                       ISNULL(f.address_line, '—') AS [Address],
                       (SELECT COUNT(*) FROM dbo.plot_ownership po WHERE po.family_id = f.family_id) AS [Owned Plots],
                       ISNULL((SELECT TOP 1 deed_reference FROM dbo.plot_ownership po WHERE po.family_id = f.family_id AND po.deed_reference IS NOT NULL), 'Pending Deed') AS [Deed Reference]
                FROM dbo.families f
                LEFT JOIN dbo.family_members fm ON fm.family_id = f.family_id AND fm.is_primary_representative = 1
                WHERE f.family_name LIKE @q OR f.family_code LIKE @q
                ORDER BY f.registered_at DESC";

            dgvFamilies.DataSource = DbHelper.GetTable(sql, new SqlParameter("@q", "%" + txtSearchFamily.Text.Trim() + "%"));
        }
    }
}
