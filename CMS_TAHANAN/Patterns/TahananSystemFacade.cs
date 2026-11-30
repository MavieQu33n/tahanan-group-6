using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;

namespace CMS_TAHANAN.Patterns
{
	public class TahananSystemFacade
	{
		private readonly string _connString;
		private readonly IPlotSubsystem _plotSubsystem;
		private readonly IPaymentSubsystem _paymentSubsystem;

		public int CurrentUserId { get; set; } = 1;
		public string CurrentEmployeeNo { get; set; } = "EMP-001";
		public string CurrentEmployeeName { get; set; } = "Elena Santos";
		public string CurrentUserRole { get; set; } = "Administrator";

		public TahananSystemFacade()
		{
			_connString = ConfigurationManager.ConnectionStrings["TahananDB"]?.ConnectionString
						  ?? "Server=localhost;Database=TahananDB;Trusted_Connection=True;TrustServerCertificate=True;";
			_plotSubsystem = new PlotSubsystem(_connString);
			_paymentSubsystem = new PaymentSubsystem(_connString);
		}

		public bool AuthenticateEmployee(string employeeNo, string email, string passcode)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				string sql = @"SELECT u.user_id, sp.employee_no, u.first_name + N' ' + u.last_name AS full_name, r.role_name
                               FROM dbo.app_users u INNER JOIN dbo.app_roles r ON r.role_id = u.role_id
                               INNER JOIN dbo.staff_profiles sp ON sp.user_id = u.user_id
                               WHERE sp.employee_no = @empNo AND u.email = @email
                               AND u.password_hash = HASHBYTES('SHA2_256', CAST(@pass AS NVARCHAR(100))) AND u.is_active = 1";
				using (SqlCommand cmd = new SqlCommand(sql, conn))
				{
					cmd.Parameters.AddWithValue("@empNo", employeeNo.Trim());
					cmd.Parameters.AddWithValue("@email", email.Trim());
					cmd.Parameters.AddWithValue("@pass", passcode.Trim());
					using (SqlDataReader r = cmd.ExecuteReader())
					{
						if (r.Read())
						{
							CurrentUserId = Convert.ToInt32(r["user_id"]);
							CurrentEmployeeNo = r["employee_no"].ToString();
							CurrentEmployeeName = r["full_name"].ToString();
							CurrentUserRole = r["role_name"].ToString().Equals("Administrator", StringComparison.OrdinalIgnoreCase) ? "Administrator" : "Sanctuary Staff";
							r.Close();
							WriteAuditLog(conn, null, "LOGIN", "app_users", CurrentEmployeeNo, $"{CurrentEmployeeName} signed in.");
							return true;
						}
					}
				}
			}
			return false;
		}

		public string ReservePlotWithDeposit(int plotId, string applicantName, string phone, int holdingDays, decimal deposit, byte paymentMethodId)
		{
			_plotSubsystem.ReservePlot(plotId, applicantName, phone, holdingDays, deposit, CurrentUserId);
			return _paymentSubsystem.RecordPaymentAndReceipt(plotId, applicantName, paymentMethodId, "Plot Reservation Deposit", deposit, CurrentUserId);
		}

		public string ProcessPayment(int plotId, string payerName, byte methodId, string purpose, decimal amount)
		{
			return _paymentSubsystem.RecordPaymentAndReceipt(plotId, payerName, methodId, purpose, amount, CurrentUserId);
		}

		public void AddNewBurialPlot(string plotCode, int sectionId, int classificationId, string gridPos, decimal price)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				SqlTransaction tx = conn.BeginTransaction();
				try
				{
					string sql = @"DECLARE @AvailID TINYINT = (SELECT plot_status_id FROM dbo.plot_statuses WHERE status_name = N'Available');
                                   INSERT INTO dbo.plots (plot_code, section_id, classification_id, plot_status_id, block_name, row_name, lot_number, grid_position, official_price)
                                   VALUES (@code, @secId, @clsId, @AvailID, N'Block 1', N'Row A', @code, @grid, @price);";
					using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
					{
						cmd.Parameters.AddWithValue("@code", plotCode.Trim().ToUpper());
						cmd.Parameters.AddWithValue("@secId", sectionId);
						cmd.Parameters.AddWithValue("@clsId", classificationId);
						cmd.Parameters.AddWithValue("@grid", gridPos.Trim());
						cmd.Parameters.AddWithValue("@price", price);
						cmd.ExecuteNonQuery();
					}
					WriteAuditLog(conn, tx, "INSERT", "plots", plotCode, $"Added plot {plotCode}");
					tx.Commit();
				}
				catch { tx.Rollback(); throw; }
			}
		}

		public string RegisterFamilyAndIssueDeed(string familyName, string phone, string address, int plotId, decimal purchasePrice)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				SqlTransaction tx = conn.BeginTransaction();
				try
				{
					string famCode = "FAM-" + DateTime.Now.ToString("mmss");
					string deedNo = "DOS-" + DateTime.Now.ToString("yyyyMMdd-HHmm");
					string sql = @"DECLARE @OccID TINYINT = (SELECT plot_status_id FROM dbo.plot_statuses WHERE status_name = N'Occupied');
                                   INSERT INTO dbo.families (family_code, family_name, phone, address_line, city, province) VALUES (@famCode, @famName, @phone, @addr, N'Davao City', N'Davao del Sur');
                                   DECLARE @NewFamID INT = SCOPE_IDENTITY();
                                   INSERT INTO dbo.plot_ownership (plot_id, family_id, ownership_start_date, deed_reference, ownership_status, recorded_by) VALUES (@plotId, @NewFamID, CAST(GETDATE() AS DATE), @deedNo, N'Active', @userId);
                                   DECLARE @NewOwnID INT = SCOPE_IDENTITY();
                                   INSERT INTO dbo.deeds_of_sale (deed_number, ownership_id, plot_id, buyer_family_id, purchase_price, notary_public_name, issued_by) VALUES (@deedNo, @NewOwnID, @plotId, @NewFamID, @price, N'Atty. Ramon Magsaysay Jr. (Davao City)', @userId);
                                   UPDATE dbo.plots SET plot_status_id = @OccID, updated_at = SYSDATETIME() WHERE plot_id = @plotId;";
					using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
					{
						cmd.Parameters.AddWithValue("@famCode", famCode);
						cmd.Parameters.AddWithValue("@famName", familyName.Trim());
						cmd.Parameters.AddWithValue("@phone", phone.Trim());
						cmd.Parameters.AddWithValue("@addr", address.Trim());
						cmd.Parameters.AddWithValue("@plotId", plotId);
						cmd.Parameters.AddWithValue("@deedNo", deedNo);
						cmd.Parameters.AddWithValue("@price", purchasePrice);
						cmd.Parameters.AddWithValue("@userId", CurrentUserId);
						cmd.ExecuteNonQuery();
					}
					WriteAuditLog(conn, tx, "INSERT", "deeds_of_sale", deedNo, $"Issued Deed {deedNo} to {familyName}");
					tx.Commit();
					return deedNo;
				}
				catch { tx.Rollback(); throw; }
			}
		}

		public string CreateMaintenanceWorkOrder(int plotId, int workTypeId, int priorityId, string description)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				SqlTransaction tx = conn.BeginTransaction();
				try
				{
					string reqCode = "MNT-" + DateTime.Now.ToString("yyyyMMddHHmmss");
					string sql = @"DECLARE @PendID TINYINT = (SELECT maintenance_status_id FROM dbo.maintenance_statuses WHERE status_name = N'Pending Dispatch');
                                   DECLARE @SecID INT = (SELECT section_id FROM dbo.plots WHERE plot_id = @plotId);
                                   INSERT INTO dbo.maintenance_requests (request_code, plot_id, section_id, work_type_id, priority_id, maintenance_status_id, request_description, target_completion_date, created_by)
                                   VALUES (@reqCode, @plotId, @SecID, @wtId, @prioId, @PendID, @desc, DATEADD(DAY, 3, CAST(GETDATE() AS DATE)), @userId);";
					using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
					{
						cmd.Parameters.AddWithValue("@reqCode", reqCode);
						cmd.Parameters.AddWithValue("@plotId", plotId);
						cmd.Parameters.AddWithValue("@wtId", workTypeId);
						cmd.Parameters.AddWithValue("@prioId", priorityId);
						cmd.Parameters.AddWithValue("@desc", description.Trim());
						cmd.Parameters.AddWithValue("@userId", CurrentUserId);
						cmd.ExecuteNonQuery();
					}
					WriteAuditLog(conn, tx, "INSERT", "maintenance_requests", reqCode, $"Created order {reqCode}");
					tx.Commit();
					return reqCode;
				}
				catch { tx.Rollback(); throw; }
			}
		}

		public DataTable LoadPlotInventory() => _plotSubsystem.GetAllPlots();
		public DataTable LoadPaymentLedger() => _paymentSubsystem.GetPaymentLedger();
		public DataTable LoadReservations() => QueryTable("SELECT r.reservation_code, r.applicant_full_name, p.plot_code, CONVERT(VARCHAR(10), r.reserved_at, 101) AS reserved_date, CONVERT(VARCHAR(10), r.expiration_date, 101) AS expiry_date, rs.status_name AS status FROM dbo.reservations r INNER JOIN dbo.plots p ON p.plot_id = r.plot_id INNER JOIN dbo.reservation_statuses rs ON rs.reservation_status_id = r.reservation_status_id ORDER BY r.reserved_at DESC");
		public DataTable LoadFamiliesAndOwnership() => QueryTable("SELECT f.family_code, ISNULL(o.ownership_status, N'Registered') AS title_status, ISNULL(o.deed_reference, N'Pending Deed') AS legal_docs, f.family_name, ISNULL(f.phone, N'—') AS primary_rep, ISNULL(p.plot_code, N'None') AS owned_plots FROM dbo.families f LEFT JOIN dbo.plot_ownership o ON o.family_id = f.family_id LEFT JOIN dbo.plots p ON p.plot_id = o.plot_id ORDER BY f.family_code");
		public DataTable LoadMaintenanceRequests() => QueryTable("SELECT mr.request_code, wt.work_type_name, p.plot_code, CONVERT(VARCHAR(10), mr.date_requested, 101) AS date_req, N'Sanctuary Crew' AS staff, mp.priority_name, ms.status_name AS status FROM dbo.maintenance_requests mr INNER JOIN dbo.maintenance_work_types wt ON wt.work_type_id = mr.work_type_id INNER JOIN dbo.plots p ON p.plot_id = mr.plot_id INNER JOIN dbo.maintenance_priorities mp ON mp.priority_id = mr.priority_id INNER JOIN dbo.maintenance_statuses ms ON ms.maintenance_status_id = mr.maintenance_status_id ORDER BY mr.date_requested DESC");
		public DataTable LoadAuditLogs() => QueryTable("SELECT TOP 50 CONVERT(VARCHAR(19), a.created_at, 120) AS timestamp, ISNULL(u.first_name + N' ' + u.last_name, N'System') AS employee, a.action_type, a.table_name, a.record_key, a.action_details FROM dbo.audit_logs a LEFT JOIN dbo.app_users u ON u.user_id = a.user_id ORDER BY a.audit_id DESC");
		public DataTable GetAvailablePlots() => QueryTable("SELECT p.plot_id, p.plot_code + N' - ' + c.classification_name + N' (₱' + FORMAT(p.official_price, 'N0') + N')' AS display_text FROM dbo.plots p INNER JOIN dbo.plot_statuses s ON s.plot_status_id = p.plot_status_id INNER JOIN dbo.plot_classifications c ON c.classification_id = p.classification_id WHERE s.status_name = N'Available' ORDER BY p.plot_code");
		public DataTable GetAllPlotsLookup() => QueryTable("SELECT plot_id, plot_code + N' (' + ISNULL(grid_position, N'-') + N')' AS display_text FROM dbo.plots ORDER BY plot_code");
		public DataTable GetSectionsLookup() => QueryTable("SELECT section_id, section_name FROM dbo.cemetery_sections ORDER BY section_name");
		public DataTable GetClassificationsLookup() => QueryTable("SELECT classification_id, classification_name FROM dbo.plot_classifications ORDER BY classification_id");
		public DataTable GetWorkTypesLookup() => QueryTable("SELECT work_type_id, work_type_name FROM dbo.maintenance_work_types ORDER BY work_type_id");
		public DataTable GetPrioritiesLookup() => QueryTable("SELECT priority_id, priority_name FROM dbo.maintenance_priorities ORDER BY priority_id");

		public DataRow LoadDashboardSummary()
		{
			DataTable dt = QueryTable("SELECT * FROM dbo.vw_dashboard_summary");
			return dt.Rows.Count > 0 ? dt.Rows[0] : null;
		}

		public string ExportSummaryCsvReport(string filePath)
		{
			DataTable plots = LoadPlotInventory();
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("TAHANAN MEMORIAL PARK REPORT");
			sb.AppendLine($"Generated By:,{CurrentEmployeeName} ({CurrentUserRole}),Date:,{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
			sb.AppendLine("Plot Code,Section & Grid,Classification,Status,Owner,Official Price");
			foreach (DataRow r in plots.Rows)
				sb.AppendLine($"\"{r[0]}\",\"{r[1]}\",\"{r[2]}\",\"{r[3]}\",\"{r[4]}\",\"{r[5]}\"");
			File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				WriteAuditLog(conn, null, "EXPORT", "reports", Path.GetFileName(filePath), "Exported CSV report.");
			}
			return filePath;
		}

		private DataTable QueryTable(string sql)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
			{
				DataTable dt = new DataTable();
				da.Fill(dt);
				return dt;
			}
		}

		private void WriteAuditLog(SqlConnection conn, SqlTransaction tx, string actionType, string tableName, string recordKey, string details)
		{
			string sql = "INSERT INTO dbo.audit_logs (user_id, action_type, table_name, record_key, action_details, workstation_name) VALUES (@uid, @act, @tbl, @key, @det, @ws)";
			using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
			{
				cmd.Parameters.AddWithValue("@uid", CurrentUserId);
				cmd.Parameters.AddWithValue("@act", actionType);
				cmd.Parameters.AddWithValue("@tbl", tableName);
				cmd.Parameters.AddWithValue("@key", recordKey);
				cmd.Parameters.AddWithValue("@det", details);
				cmd.Parameters.AddWithValue("@ws", Environment.MachineName);
				cmd.ExecuteNonQuery();
			}
		}
	}
}
