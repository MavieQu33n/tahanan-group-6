using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class frmBurialPlot : Form
    {
        public frmBurialPlot()
        {
            InitializeComponent();
            cmbStatus.Items.AddRange(new object[] { "Available", "Occupied", "Reserved" });
            cmbStatus.SelectedIndex = 0;

            btnCancelPlot.Click += (s, e) => this.Close();
            btnSavePlot.Click += BtnSavePlot_Click;
        }

        private void BtnSavePlot_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlotID.Text))
            {
                MessageBox.Show("Please enter a Plot ID.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string secName = string.IsNullOrWhiteSpace(txtSanctuarySec.Text) ? "Garden of Peace" : txtSanctuarySec.Text.Trim();
            string pType = string.IsNullOrWhiteSpace(txtPlotType.Text) ? "Standard Plot (Lawn Lot)" : txtPlotType.Text.Trim();

            DbHelper.ExecuteNonQuery(@"
                IF NOT EXISTS (SELECT 1 FROM dbo.cemetery_sections WHERE section_name = @sec)
                    INSERT INTO dbo.cemetery_sections (section_code, section_name) VALUES (LEFT(NEWID(), 8), @sec);
                IF NOT EXISTS (SELECT 1 FROM dbo.plot_classifications WHERE classification_name = @cls)
                    INSERT INTO dbo.plot_classifications (classification_code, classification_name, standard_price) VALUES (LEFT(NEWID(), 8), @cls, @price);",
                new SqlParameter("@sec", secName),
                new SqlParameter("@cls", pType),
                new SqlParameter("@price", numPlotPrice.Value));

            string sql = @"
                INSERT INTO dbo.plots (plot_code, section_id, classification_id, plot_status_id, block_name, row_name, grid_position, official_price, field_notes)
                VALUES (
                    @code,
                    (SELECT TOP 1 section_id FROM dbo.cemetery_sections WHERE section_name = @sec),
                    (SELECT TOP 1 classification_id FROM dbo.plot_classifications WHERE classification_name = @cls),
                    (SELECT TOP 1 plot_status_id FROM dbo.plot_statuses WHERE status_name = @status),
                    @blk, @row, CONCAT(@blk, '-', @row), @price, @notes
                )";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@code", txtPlotID.Text.Trim()),
                new SqlParameter("@sec", secName),
                new SqlParameter("@cls", pType),
                new SqlParameter("@status", cmbStatus.Text),
                new SqlParameter("@blk", txtBlock.Text.Trim()),
                new SqlParameter("@row", txtRow.Text.Trim()),
                new SqlParameter("@price", numPlotPrice.Value),
                new SqlParameter("@notes", txtPlotNotes.Text.Trim()));

            MessageBox.Show("Burial Plot saved to registry!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
