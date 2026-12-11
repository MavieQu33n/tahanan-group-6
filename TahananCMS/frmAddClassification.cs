using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class frmAddClassification : Form
    {
        public frmAddClassification()
        {
            InitializeComponent();
            cmbClassStatus.Items.AddRange(new object[] { "ACTIVE", "INACTIVE" });
            cmbClassStatus.SelectedIndex = 0;

            btnCancelClass.Click += (s, e) => this.Close();
            btnSaveClass.Click += BtnSaveClass_Click;
        }

        private void BtnSaveClass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClassCode.Text) || string.IsNullOrWhiteSpace(txtClassName.Text))
            {
                MessageBox.Show("Classification Code and Name are required.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            short.TryParse(new string(TXTCAPCITY.Text.Where(char.IsDigit).ToArray()), out short cap);
            if (cap <= 0) cap = 1;

            string fullDesc = $"{txtClassDesc.Text.Trim()} | Dim: {txtClassDimensions.Text.Trim()}";

            string sql = @"
                INSERT INTO dbo.plot_classifications (classification_code, classification_name, description, interment_capacity, standard_price, is_active)
                VALUES (@code, @name, @desc, @cap, @price, @active)";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@code", txtClassCode.Text.Trim()),
                new SqlParameter("@name", txtClassName.Text.Trim()),
                new SqlParameter("@desc", fullDesc),
                new SqlParameter("@cap", cap),
                new SqlParameter("@price", NUMOR.Value),
                new SqlParameter("@active", cmbClassStatus.Text == "ACTIVE" ? 1 : 0));

            MessageBox.Show("Grave Classification saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
