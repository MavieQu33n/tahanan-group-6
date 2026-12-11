using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class ucPaymentsTransactions : UserControl
    {
        public ucPaymentsTransactions()
        {
            InitializeComponent();
            cmbPaymentStatus.Items.AddRange(new object[] { "All", "Paid", "Partially Paid", "Pending" });
            cmbPaymentStatus.SelectedIndex = 0;

            btnRecordPayment.Click += (s, e) =>
            {
                using (frmRecordPayment modal = new frmRecordPayment())
                {
                    if (modal.ShowDialog() == DialogResult.OK) LoadPayments();
                }
            };
            txtSearchPayment.TextChanged += (s, e) => LoadPayments();
            cmbPaymentStatus.SelectedIndexChanged += (s, e) => LoadPayments();
            LoadPayments();
        }

        public void LoadPayments()
        {
            decimal total = Convert.ToDecimal(DbHelper.ExecuteScalar("SELECT ISNULL(SUM(amount),0) FROM dbo.payments"));
            lblTotalCollected.Text = "₱" + total.ToString("N2");
            lblTotalTrans.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.payments").ToString();
            decimal monthTotal = Convert.ToDecimal(DbHelper.ExecuteScalar("SELECT ISNULL(SUM(amount),0) FROM dbo.payments WHERE MONTH(payment_date)=MONTH(GETDATE())"));
            lblMonthCollected.Text = "₱" + monthTotal.ToString("N2");

            string status = cmbPaymentStatus.SelectedItem?.ToString() ?? "All";
            string sql = @"
                SELECT ISNULL(receipt_number, transaction_code) AS [Official Receipt],
                       payer_name AS [Payer Name],
                       ISNULL(plot_code, 'General') AS [Plot ID],
                       payment_purpose AS [Purpose],
                       FORMAT(amount, 'N2') AS [Amount (PHP)],
                       payment_method AS [Channel],
                       payment_status AS [Status],
                       FORMAT(payment_date, 'MMM dd, yyyy') AS [Date]
                FROM dbo.vw_payment_ledger
                WHERE (@st = 'All' OR payment_status = @st)
                  AND (payer_name LIKE @q OR ISNULL(receipt_number,'') LIKE @q OR ISNULL(plot_code,'') LIKE @q)
                ORDER BY payment_date DESC";

            dgvPayments.DataSource = DbHelper.GetTable(sql,
                new SqlParameter("@st", status),
                new SqlParameter("@q", "%" + txtSearchPayment.Text.Trim() + "%"));
        }
    }
}
