using System;
using System.Data;
using System.Data.SqlClient;

namespace CMS_TAHANAN.Patterns
{
	public class PaymentSubsystem : IPaymentSubsystem
	{
		private readonly string _connString;

		public PaymentSubsystem(string connString)
		{
			_connString = connString;
		}

		public DataTable GetPaymentLedger()
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM dbo.vw_payment_ledger ORDER BY payment_date DESC", conn))
			{
				DataTable dt = new DataTable();
				da.Fill(dt);
				return dt;
			}
		}

		public string RecordPaymentAndReceipt(int plotId, string payerName, byte methodId, string purpose, decimal amount, int userId)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				SqlTransaction tx = conn.BeginTransaction();
				try
				{
					string txnCode = "TXN-" + DateTime.Now.ToString("yyyyMMddHHmmss");
					string orNumber = "OR-" + DateTime.Now.ToString("yyyyMMddHHmmss");

					string sql = @"
                        INSERT INTO dbo.payments (payment_reference, plot_id, payer_name, payment_method_id, payment_purpose, amount, payment_status, recorded_by)
                        VALUES (@txnCode, @plotId, @payerName, @methodId, @purpose, @amount, N'Paid', @userId);

                        DECLARE @NewPayID INT = SCOPE_IDENTITY();

                        INSERT INTO dbo.official_receipts (receipt_number, payment_id, issued_by)
                        VALUES (@orNum, @NewPayID, @userId);

                        INSERT INTO dbo.audit_logs (user_id, action_type, table_name, record_key, action_details, workstation_name)
                        VALUES (@userId, N'INSERT', N'payments', @txnCode, N'Recorded payment & issued ' + @orNum, @ws);";


					using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
					{
						cmd.Parameters.AddWithValue("@txnCode", txnCode);
						cmd.Parameters.AddWithValue("@orNum", orNumber);
						cmd.Parameters.AddWithValue("@plotId", plotId);
						cmd.Parameters.AddWithValue("@payerName", payerName);
						cmd.Parameters.AddWithValue("@methodId", methodId);
						cmd.Parameters.AddWithValue("@purpose", purpose);
						cmd.Parameters.AddWithValue("@amount", amount);
						cmd.Parameters.AddWithValue("@userId", userId);
						cmd.Parameters.AddWithValue("@ws", Environment.MachineName);
						cmd.ExecuteNonQuery();
					}
					tx.Commit();
					return orNumber;
				}
				catch
				{
					tx.Rollback();
					throw;
				}
			}
		}
	}
}
