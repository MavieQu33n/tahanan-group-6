using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class frmRecordPayment : Form
    {
        public frmRecordPayment()
        {
            InitializeComponent();
            DataTable dt = DbHelper.GetTable("SELECT plot_id, plot_code FROM dbo.plots");
            cmbTarget.DataSource = dt;
            cmbTarget.DisplayMember = "plot_code";
            cmbTarget.ValueMember = "plot_id";

            cmbPayment.Items.AddRange(new object[] { "Cash", "Bank Transfer", "Check", "Other Manual Payment" });
            cmbPayment.SelectedIndex = 0;

            btnCancelRecord.Click += (s, e) => this.Close();
            btnSaveRecord.Click += BtnSaveRecord_Click;
        }

        private void BtnSaveRecord_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPayer.Text) || numAmount.Value <= 0)
            {
                MessageBox.Show("Enter Payer Name and a valid Amount.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string txnCode = "TXN-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            string orNum = "OR-" + DateTime.Now.ToString("yyyyMMddHHmm");
            object pid = cmbTarget.SelectedValue ?? (object)DBNull.Value;

            string sql = @"
                INSERT INTO dbo.payments (transaction_code, plot_id, payer_name, payment_method_id, payment_status_id, payment_purpose, payment_particulars, amount)
                VALUES (
                    @txn, @pid, @payer,
                    ISNULL((SELECT TOP 1 payment_method_id FROM dbo.payment_methods WHERE method_name = @method), 1),
                    (SELECT TOP 1 payment_status_id FROM dbo.payment_statuses WHERE status_name = 'Paid'),
                    @purpose, @part, @amt
                );
                DECLARE @payId BIGINT = SCOPE_IDENTITY();
                INSERT INTO dbo.official_receipts (receipt_number, payment_id, issued_to)
                VALUES (@or, @payId, @payer);";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@txn", txnCode),
                new SqlParameter("@pid", pid),
                new SqlParameter("@payer", txtPayer.Text.Trim()),
                new SqlParameter("@method", cmbPayment.Text),
                new SqlParameter("@purpose", string.IsNullOrWhiteSpace(txtParticulars.Text) ? "Plot / Sanctuary Payment" : txtParticulars.Text.Trim()),
                new SqlParameter("@part", txtParticulars.Text.Trim()),
                new SqlParameter("@amt", numAmount.Value),
                new SqlParameter("@or", orNum));

            MessageBox.Show($"Payment Recorded!\nOfficial Receipt Issued: {orNum}", "Official Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
