using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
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
		public bool IsPreviewMode { get; private set; }

		public TahananSystemFacade()
		{
			_connString = ConfigurationManager.ConnectionStrings["TahananDB"]?.ConnectionString
						  ?? "Server=localhost;Database=TahananDB;Trusted_Connection=True;TrustServerCertificate=True;";
			_plotSubsystem = new PlotSubsystem(_connString);
			_paymentSubsystem = new PaymentSubsystem(_connString);
		}

		private static DataTable _mockEmployees;
		private static DataTable _mockPlots;
		private static DataTable _mockReservations;
		private static DataTable _mockFamilies;
		private static DataTable _mockMaintenance;
		private static DataTable _mockPayments;

		private void EnsureMockDataInitialized()
		{
			if (_mockEmployees != null) return;

			// 1. Staff Directory (EMP-002 updated to Marco Reyes, Julia removed)
			_mockEmployees = new DataTable();
			_mockEmployees.Columns.AddRange(new[] {
		new DataColumn("employee_no"), new DataColumn("full_name"),
		new DataColumn("email"), new DataColumn("role_name"), new DataColumn("status")
	});
			_mockEmployees.Rows.Add("EMP-001", "Elena Santos", "elena.santos@tahanan.local", "Administrator", "Active");
			_mockEmployees.Rows.Add("EMP-002", "Marco Reyes", "marco.reyes@tahanan.local", "Sanctuary Staff", "Active");
			_mockEmployees.Rows.Add("EMP-003", "Camille Dizon", "camille.dizon@tahanan.local", "Sanctuary Staff", "Active");

			// 2. Burial Plots
			_mockPlots = new DataTable();
			_mockPlots.Columns.AddRange(new[] {
		new DataColumn("plot_code"), new DataColumn("section"),
		new DataColumn("classification"), new DataColumn("status"), new DataColumn("price")
	});
			_mockPlots.Rows.Add("A-101", "North Lawn", "Lawn Lot", "Available", "45,000.00");
			_mockPlots.Rows.Add("A-102", "North Lawn", "Lawn Lot", "Reserved", "45,000.00");
			_mockPlots.Rows.Add("B-201", "East Garden", "Garden Lot", "Occupied", "95,000.00");
			_mockPlots.Rows.Add("C-301", "Heritage Estates", "Family Estate", "Available", "280,000.00");

			// 3. Reservations
			_mockReservations = new DataTable();
			_mockReservations.Columns.AddRange(new[] {
		new DataColumn("reservation_code"), new DataColumn("applicant_full_name"),
		new DataColumn("plot_code"), new DataColumn("reserved_date"),
		new DataColumn("expiry_date"), new DataColumn("status")
	});
			_mockReservations.Rows.Add("RSV-2026-031", "Maria Santos", "PLT-2026-083", DateTime.Now.AddDays(-13).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(14).ToString("yyyy-MM-dd"), "Pending");
			_mockReservations.Rows.Add("RSV-2026-030", "Roberto Tan", "PLT-2026-077", DateTime.Now.AddDays(-17).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(7).ToString("yyyy-MM-dd"), "Complete");
			_mockReservations.Rows.Add("RSV-2026-029", "Beatriz Villanueva", "PLT-2026-072", DateTime.Now.AddDays(-27).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd"), "Expired");
			_mockReservations.Rows.Add("RSV-2026-028", "Eduardo Manalo", "PLT-2026-065", DateTime.Now.AddDays(-23).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(-10).ToString("yyyy-MM-dd"), "Complete");
			_mockReservations.Rows.Add("RSV-2026-027", "Corazon Mendoza", "PLT-2026-079", DateTime.Now.AddDays(-15).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd"), "Pending");
			_mockReservations.Rows.Add("RSV-2026-026", "Gabriel Alcantara", "PLT-2026-054", DateTime.Now.AddDays(-36).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(-22).ToString("yyyy-MM-dd"), "Cancelled");

			// 4. Families & Ownership
			_mockFamilies = new DataTable();
			_mockFamilies.Columns.AddRange(new[] {
		new DataColumn("family_id"), new DataColumn("family_name"),
		new DataColumn("primary_contact"), new DataColumn("phone_number"), new DataColumn("deed_number")
	});
			_mockFamilies.Rows.Add("FAM-001", "Dela Cruz Family", "Roberto Dela Cruz", "0917-555-0101", "Pending");
			_mockFamilies.Rows.Add("FAM-002", "Mendoza Family", "Clarissa Mendoza", "0918-555-0202", "DOS-2026-0001");

			// 5. Maintenance Requests
			_mockMaintenance = new DataTable();
			_mockMaintenance.Columns.AddRange(new[] {
		new DataColumn("request_id"), new DataColumn("plot_code"),
		new DataColumn("task_description"), new DataColumn("priority"), new DataColumn("status")
	});
			_mockMaintenance.Rows.Add("MNT-001", "B-201", "Trim grass and clean granite marker", "Normal", "Pending");
			_mockMaintenance.Rows.Add("MNT-002", "A-102", "Level soil prior to scheduled interment", "High", "In Progress");

			// 6. Payments
			_mockPayments = new DataTable();
			_mockPayments.Columns.AddRange(new[] {
		new DataColumn("or_number"), new DataColumn("family_name"),
		new DataColumn("plot_code"), new DataColumn("amount"), new DataColumn("payment_type")
	});
			_mockPayments.Rows.Add("OR-2026-0001", "Dela Cruz Family", "A-102", "10,000.00", "Reservation Deposit");
			_mockPayments.Rows.Add("OR-2026-0002", "Mendoza Family", "B-201", "95,000.00", "Full Lot Purchase");
		}


		public DataTable LoadEmployeeDirectory()
		{
			EnsureMockDataInitialized();
			try
			{
				DataTable dt = new DataTable();
				const string sql = @"
            SELECT sp.employee_no, (u.first_name + ' ' + u.last_name) AS full_name,
                   u.email, r.role_name,
                   CASE WHEN u.is_active = 1 THEN 'Active' ELSE 'Revoked' END AS status
            FROM dbo.staff_profiles sp
            INNER JOIN dbo.app_users u ON sp.user_id = u.user_id
            INNER JOIN dbo.app_roles r ON u.role_id = r.role_id;";
				using (SqlConnection conn = new SqlConnection(_connString))
				using (SqlDataAdapter adapter = new SqlDataAdapter(sql, conn))
				{
					adapter.Fill(dt);
				}
				return dt.Rows.Count > 0 ? dt : _mockEmployees;
			}
			catch
			{
				return _mockEmployees;
			}
		}

		public string RemoveOrRevokeStaffAccount(string employeeNo)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				using (SqlTransaction tx = conn.BeginTransaction())
				{
					try
					{
						// 1. Find the user_id linked to this employee_no
						int userId = 0;
						const string getUserSql = "SELECT user_id FROM dbo.staff_profiles WHERE employee_no = @empNo;";
						using (SqlCommand cmdGet = new SqlCommand(getUserSql, conn, tx))
						{
							cmdGet.Parameters.AddWithValue("@empNo", employeeNo.Trim());
							object result = cmdGet.ExecuteScalar();
							if (result == null) return "Employee record not found.";
							userId = Convert.ToInt32(result);
						}

						// 2. Try hard-deleting from staff_profiles and app_users
						try
						{
							using (SqlCommand cmdDelStaff = new SqlCommand("DELETE FROM dbo.staff_profiles WHERE user_id = @uid;", conn, tx))
							{
								cmdDelStaff.Parameters.AddWithValue("@uid", userId);
								cmdDelStaff.ExecuteNonQuery();
							}
							using (SqlCommand cmdDelUser = new SqlCommand("DELETE FROM dbo.app_users WHERE user_id = @uid;", conn, tx))
							{
								cmdDelUser.Parameters.AddWithValue("@uid", userId);
								cmdDelUser.ExecuteNonQuery();
							}
							tx.Commit();
							return "Staff account permanently removed.";
						}
						catch (SqlException)
						{
							// 3. Fallback: If linked to audit logs/payments, revoke access instead
							tx.Rollback();
							using (SqlCommand cmdRevoke = new SqlCommand("UPDATE dbo.app_users SET is_active = 0 WHERE user_id = @uid;", conn))
							{
								cmdRevoke.Parameters.AddWithValue("@uid", userId);
								cmdRevoke.ExecuteNonQuery();
							}
							return "Account has transaction history, so access was Revoked (deactivated).";
						}
					}
					catch
					{
						if (tx.Connection != null) tx.Rollback();
						throw;
					}
				}
			}
		}

		public void AuthorizeEmployee(string employeeNo, string fullName, string email, string department, string roleName, string passcode)
		{
			string[] nameParts = fullName.Trim().Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
			if (nameParts.Length != 2)
				throw new ArgumentException("Enter the employee's first and last name.", nameof(fullName));

			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				string departmentColumn = GetDepartmentColumn(conn);
				if (departmentColumn == null)
					throw new InvalidOperationException("The staff_profiles table has no department or department_name column. No employee was added.");

				using (SqlTransaction tx = conn.BeginTransaction())
				{
					try
					{
						int roleId;
					using (SqlCommand roleCommand = new SqlCommand("SELECT role_id FROM dbo.app_roles WHERE role_name = @roleName", conn, tx))
					{
						roleCommand.Parameters.AddWithValue("@roleName", roleName.Trim());
						object result = roleCommand.ExecuteScalar();
						if (result == null || result == DBNull.Value)
							throw new InvalidOperationException("The selected employee role does not exist in the database.");
						roleId = Convert.ToInt32(result);
					}

					using (SqlCommand duplicateCommand = new SqlCommand(@"SELECT COUNT(*) FROM dbo.staff_profiles sp
													 LEFT JOIN dbo.app_users u ON u.user_id = sp.user_id
													 WHERE sp.employee_no = @employeeNo OR u.email = @email", conn, tx))
					{
						duplicateCommand.Parameters.AddWithValue("@employeeNo", employeeNo.Trim());
						duplicateCommand.Parameters.AddWithValue("@email", email.Trim());
						if (Convert.ToInt32(duplicateCommand.ExecuteScalar()) > 0)
							throw new InvalidOperationException("An employee with that ID or email already exists.");
					}

					int userId;
					using (SqlCommand userCommand = new SqlCommand(@"INSERT INTO dbo.app_users
											(first_name, last_name, email, password_hash, role_id, is_active)
											VALUES (@firstName, @lastName, @email,
											HASHBYTES('SHA2_256', CAST(@passcode AS NVARCHAR(100))), @roleId, 1);
											SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx))
					{
						userCommand.Parameters.AddWithValue("@firstName", nameParts[0]);
						userCommand.Parameters.AddWithValue("@lastName", nameParts[1]);
						userCommand.Parameters.AddWithValue("@email", email.Trim());
						userCommand.Parameters.AddWithValue("@passcode", passcode.Trim());
						userCommand.Parameters.AddWithValue("@roleId", roleId);
						userId = Convert.ToInt32(userCommand.ExecuteScalar());
					}

					string staffSql = "INSERT INTO dbo.staff_profiles (user_id, employee_no, [" + departmentColumn + "]) VALUES (@userId, @employeeNo, @department)";
					using (SqlCommand staffCommand = new SqlCommand(staffSql, conn, tx))
					{
						staffCommand.Parameters.AddWithValue("@userId", userId);
						staffCommand.Parameters.AddWithValue("@employeeNo", employeeNo.Trim());
						staffCommand.Parameters.AddWithValue("@department", department.Trim());
						staffCommand.ExecuteNonQuery();
					}

					WriteAuditLog(conn, tx, "INSERT", "staff_profiles", employeeNo.Trim(), "Authorized employee " + fullName.Trim() + ".");
					tx.Commit();
				}
				catch
				{
					tx.Rollback();
					throw;
				}
			}
		}
		}

		private string GetDepartmentColumn(SqlConnection conn)
		{
			using (SqlCommand command = new SqlCommand(@"SELECT TOP 1 name FROM sys.columns
													 WHERE object_id = OBJECT_ID(N'dbo.staff_profiles')
													 AND name IN (N'department', N'department_name')
													 ORDER BY CASE name WHEN N'department' THEN 0 ELSE 1 END", conn))
			{
				return command.ExecuteScalar() as string;
			}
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
							IsPreviewMode = false;
							r.Close();
							WriteAuditLog(conn, null, "LOGIN", "app_users", CurrentEmployeeNo, $"{CurrentEmployeeName} signed in.");
							return true;
						}
					}
				}
			}
			return false;
		}

		public string ReservePlotWithDeposit(int plotId, string applicantName, string phone, string email, string remarks, int holdingDays, decimal deposit, byte paymentMethodId)
		{
			_plotSubsystem.ReservePlot(plotId, applicantName, phone, email, remarks, holdingDays, deposit, CurrentUserId);
			return _paymentSubsystem.RecordPaymentAndReceipt(plotId, applicantName, paymentMethodId, "Plot Reservation Deposit", deposit, CurrentUserId);
		}

		public string ProcessPayment(int plotId, string payerName, byte methodId, string purpose, decimal amount)
		{
			return _paymentSubsystem.RecordPaymentAndReceipt(plotId, payerName, methodId, purpose, amount, CurrentUserId);
		}

		public void AddNewBurialPlot(string plotCode, int sectionId, int classificationId, string statusName, string blockName, string rowName, string notes, decimal price)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				SqlTransaction tx = conn.BeginTransaction();
				try
				{
					int statusId;
					using (SqlCommand statusCommand = new SqlCommand("SELECT plot_status_id FROM dbo.plot_statuses WHERE status_name = @statusName", conn, tx))
					{
						statusCommand.Parameters.AddWithValue("@statusName", statusName);
						object result = statusCommand.ExecuteScalar();
						if (result == null || result == DBNull.Value)
							throw new InvalidOperationException("The selected plot status does not exist in the database.");
						statusId = Convert.ToInt32(result);
					}

					string notesColumn = null;
					if (!string.IsNullOrWhiteSpace(notes))
					{
						using (SqlCommand notesCommand = new SqlCommand(@"SELECT TOP 1 name FROM sys.columns
							WHERE object_id = OBJECT_ID(N'dbo.plots') AND name IN (N'field_notes', N'marker_specifications', N'plot_notes', N'notes')
							ORDER BY CASE name WHEN N'field_notes' THEN 0 WHEN N'marker_specifications' THEN 1 WHEN N'plot_notes' THEN 2 ELSE 3 END", conn, tx))
							notesColumn = notesCommand.ExecuteScalar() as string;
						if (notesColumn == null)
							throw new InvalidOperationException("This database has no field-notes column. The notes were not saved; add a notes column before entering specifications.");
					}

					string columns = "plot_code, section_id, classification_id, plot_status_id, block_name, row_name, lot_number, grid_position, official_price";
					string values = "@code, @secId, @clsId, @statusId, @block, @row, @row, @row, @price";
					if (notesColumn != null)
					{
						columns += ", [" + notesColumn + "]";
						values += ", @notes";
					}
					string sql = "INSERT INTO dbo.plots (" + columns + ") VALUES (" + values + ")";
					using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
					{
						cmd.Parameters.AddWithValue("@code", plotCode.Trim().ToUpper());
						cmd.Parameters.AddWithValue("@secId", sectionId);
						cmd.Parameters.AddWithValue("@clsId", classificationId);
						cmd.Parameters.AddWithValue("@statusId", statusId);
						cmd.Parameters.AddWithValue("@block", blockName.Trim());
						cmd.Parameters.AddWithValue("@row", rowName.Trim());
						cmd.Parameters.AddWithValue("@price", price);
						if (notesColumn != null) cmd.Parameters.AddWithValue("@notes", notes.Trim());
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

		public DataTable GetFamiliesLookup()
		{
			return QueryTable("SELECT family_id, family_code + N' — ' + family_name AS display_text FROM dbo.families ORDER BY family_name");
		}

		public string IssueDeedForExistingFamily(int familyId, int plotId, decimal purchasePrice, string notaryName)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				SqlTransaction tx = conn.BeginTransaction();
				try
				{
					string deedNo = "DOS-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
					string sql = @"
                        DECLARE @OccID TINYINT = (SELECT TOP 1 plot_status_id FROM dbo.plot_statuses WHERE status_name = N'Occupied');

                        INSERT INTO dbo.plot_ownership (plot_id, family_id, ownership_start_date, deed_reference, ownership_status, recorded_by)
                        VALUES (@plotId, @famId, CAST(GETDATE() AS DATE), @deedNo, N'Active', @userId);

                        DECLARE @NewOwnID INT = SCOPE_IDENTITY();

                        INSERT INTO dbo.deeds_of_sale (deed_number, ownership_id, plot_id, buyer_family_id, purchase_price, notary_public_name, issued_by)
                        VALUES (@deedNo, @NewOwnID, @plotId, @famId, @price, @notary, @userId);

                        UPDATE dbo.plots SET plot_status_id = @OccID, updated_at = SYSDATETIME() WHERE plot_id = @plotId;";

					using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
					{
						cmd.Parameters.AddWithValue("@plotId", plotId);
						cmd.Parameters.AddWithValue("@famId", familyId);
						cmd.Parameters.AddWithValue("@deedNo", deedNo);
						cmd.Parameters.AddWithValue("@price", purchasePrice);
						cmd.Parameters.AddWithValue("@notary", string.IsNullOrWhiteSpace(notaryName) ? "Atty. Ramon Magsaysay Jr. (Davao City)" : notaryName.Trim());
						cmd.Parameters.AddWithValue("@userId", CurrentUserId);
						cmd.ExecuteNonQuery();
					}

					WriteAuditLog(conn, tx, "INSERT", "deeds_of_sale", deedNo, $"Issued Notarized Deed of Sale {deedNo} for Plot ID {plotId}");
					tx.Commit();
					return deedNo;
				}
				catch { tx.Rollback(); throw; }
			}
		}

		public string GetDeedCertificateText(string deedNumber)
		{
			DataTable dt = QueryTable($@"
                SELECT TOP 1 d.deed_number, d.execution_date, d.purchase_price, d.notary_public_name,
                       f.family_name, f.address_line, p.plot_code, c.classification_name, s.section_name
                FROM dbo.deeds_of_sale d
                INNER JOIN dbo.families f ON f.family_id = d.buyer_family_id
                INNER JOIN dbo.plots p ON p.plot_id = d.plot_id
                INNER JOIN dbo.plot_classifications c ON c.classification_id = p.classification_id
                INNER JOIN dbo.cemetery_sections s ON s.section_id = p.section_id
                WHERE d.deed_number = N'{deedNumber.Replace("'", "''")}'");

			if (dt.Rows.Count == 0) return "";
			DataRow r = dt.Rows[0];
			return "REPUBLIC OF THE PHILIPPINES\nCITY OF DAVAO\n\n" +
				   $"NOTARIZED DEED OF SALE OF BURIAL PLOT\nDocument No.: {r["deed_number"]}\nDate Executed: {Convert.ToDateTime(r["execution_date"]):MMMM dd, yyyy}\n\n" +
				   $"KNOW ALL MEN BY THESE PRESENTS:\n\n" +
				   $"TAHANAN MEMORIAL PARK, a memorial sanctuary operating in Davao City, Philippines, for and in consideration of the sum of PHP {Convert.ToDecimal(r["purchase_price"]):N2}, hereby sells, transfers, and conveys perpetual interment rights over:\n\n" +
				   $"  • Plot Code: {r["plot_code"]}\n" +
				   $"  • Section: {r["section_name"]}\n" +
				   $"  • Classification: {r["classification_name"]}\n\n" +
				   $"UNTO AND IN FAVOR OF:\n" +
				   $"  • Buyer / Family: {r["family_name"]}\n" +
				   $"  • Address: {r["address_line"]}\n\n" +
				   $"Subject to Presidential Decree No. 856 (Code on Sanitation) and HLURB Resolution No. 941.\n\n" +
				   $"Notarized By: {r["notary_public_name"]}";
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

		public void UpdateMaintenanceStatus(int requestId, string newStatus)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				string sql = @"UPDATE dbo.maintenance_requests 
							   SET status_name = @status 
							   WHERE request_id = @id";
				using (SqlCommand cmd = new SqlCommand(sql, conn))
				{
					cmd.Parameters.AddWithValue("@status", newStatus.Trim());
					cmd.Parameters.AddWithValue("@id", requestId);
					cmd.ExecuteNonQuery();
				}
				WriteAuditLog(conn, null, "UPDATE", "maintenance_requests", requestId.ToString(),
					$"Updated maintenance request #{requestId} status to {newStatus}.");
			}
		}

		public void UpdatePlotStatus(int plotId, string newStatusName)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				string sql = @"UPDATE dbo.plots 
							   SET status_id = (SELECT TOP 1 status_id FROM dbo.plot_statuses WHERE status_name = @status) 
							   WHERE plot_id = @plotId";
				using (SqlCommand cmd = new SqlCommand(sql, conn))
				{
					cmd.Parameters.AddWithValue("@status", newStatusName.Trim());
					cmd.Parameters.AddWithValue("@plotId", plotId);
					cmd.ExecuteNonQuery();
				}
				WriteAuditLog(conn, null, "UPDATE", "plots", plotId.ToString(),
					$"Changed plot #{plotId} status to {newStatusName}.");
			}
		}

		public void UpdateReservationStatus(string reservationCode, string statusName, bool releasePlot = false)
		{
			EnsureMockDataInitialized();
			string databaseStatus = statusName.Equals("Complete", StringComparison.OrdinalIgnoreCase) ||
				statusName.Equals("Completed", StringComparison.OrdinalIgnoreCase) ? "Confirmed" : statusName;
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				try
				{
					conn.Open();
				}
				catch (SqlException)
				{
					if (UpdateMockReservationStatus(reservationCode, statusName)) return;
					throw;
				}

				using (SqlTransaction tx = conn.BeginTransaction())
				{
					try
					{
						object statusId;
						using (SqlCommand cmd = new SqlCommand(
							"SELECT TOP 1 reservation_status_id FROM dbo.reservation_statuses WHERE status_name = @statusName", conn, tx))
						{
							cmd.Parameters.AddWithValue("@statusName", databaseStatus);
							statusId = cmd.ExecuteScalar();
						}
						if (statusId == null || statusId == DBNull.Value)
							throw new InvalidOperationException("Reservation status '" + databaseStatus + "' is not configured in the database.");

						using (SqlCommand cmd = new SqlCommand(
							"UPDATE dbo.reservations SET reservation_status_id = @statusId WHERE reservation_code = @reservationCode", conn, tx))
						{
							cmd.Parameters.AddWithValue("@statusId", statusId);
							cmd.Parameters.AddWithValue("@reservationCode", reservationCode);
							if (cmd.ExecuteNonQuery() == 0)
								throw new InvalidOperationException("Reservation " + reservationCode + " was not found.");
						}

						if (releasePlot)
						{
							using (SqlCommand cmd = new SqlCommand(
								"UPDATE dbo.plots SET plot_status_id = (SELECT TOP 1 plot_status_id FROM dbo.plot_statuses WHERE status_name = N'Available') WHERE plot_id = (SELECT TOP 1 plot_id FROM dbo.reservations WHERE reservation_code = @reservationCode)", conn, tx))
							{
								cmd.Parameters.AddWithValue("@reservationCode", reservationCode);
								cmd.ExecuteNonQuery();
							}
						}

						WriteAuditLog(conn, tx, "UPDATE", "reservations", reservationCode,
							$"Changed reservation {reservationCode} status to {statusName}.{(releasePlot ? " Plot released to Available." : string.Empty)}");
						tx.Commit();
						UpdateMockReservationStatus(reservationCode, statusName);
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		private bool UpdateMockReservationStatus(string reservationCode, string statusName)
		{
			foreach (DataRow row in _mockReservations.Rows)
			{
				if (Convert.ToString(row["reservation_code"]).Equals(reservationCode, StringComparison.OrdinalIgnoreCase))
				{
					row["status"] = statusName;
					return true;
				}
			}
			return false;
		}

		public void CancelReservationAndReleasePlot(int reservationId, int plotId)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				using (SqlTransaction tx = conn.BeginTransaction())
				{
					try
					{
						using (SqlCommand cmdRes = new SqlCommand(
							"UPDATE dbo.reservations SET status_name = 'Cancelled' WHERE reservation_id = @resId", conn, tx))
						{
							cmdRes.Parameters.AddWithValue("@resId", reservationId);
							cmdRes.ExecuteNonQuery();
						}

						using (SqlCommand cmdPlot = new SqlCommand(
							@"UPDATE dbo.plots 
							  SET status_id = (SELECT TOP 1 status_id FROM dbo.plot_statuses WHERE status_name = 'Available') 
							  WHERE plot_id = @plotId", conn, tx))
						{
							cmdPlot.Parameters.AddWithValue("@plotId", plotId);
							cmdPlot.ExecuteNonQuery();
						}

						WriteAuditLog(conn, tx, "UPDATE", "reservations", reservationId.ToString(),
							$"Cancelled reservation #{reservationId} and released plot #{plotId} back to Available.");
						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public DataTable LoadPlotInventory()
		{
			EnsureMockDataInitialized();
			try { return _plotSubsystem.GetAllPlots(); }
			catch { return _mockPlots; }
		}

		public DataTable LoadPaymentLedger()
		{
			EnsureMockDataInitialized();
			try { return _paymentSubsystem.GetPaymentLedger(); }
			catch { return _mockPayments; }
		}

		public DataTable LoadReservations()
		{
			EnsureMockDataInitialized();
			try
			{
				DataTable reservations = QueryTable("SELECT r.reservation_code, r.applicant_full_name, p.plot_code, CONVERT(VARCHAR(10), r.reserved_at, 101) AS reserved_date, CONVERT(VARCHAR(10), r.expiration_date, 101) AS expiry_date, rs.status_name AS status FROM dbo.reservations r INNER JOIN dbo.plots p ON r.plot_id = p.plot_id LEFT JOIN dbo.reservation_statuses rs ON r.reservation_status_id = rs.reservation_status_id ORDER BY r.reservation_id DESC;");
				if (reservations.Columns.Contains("status"))
				{
					foreach (DataRow row in reservations.Rows)
					{
						string status = Convert.ToString(row["status"]);
						if (status.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) || status.Equals("Active", StringComparison.OrdinalIgnoreCase))
							row["status"] = "Complete";
					}
				}
				return reservations;
			}
			catch { return _mockReservations.Copy(); }
		}

		public DataTable LoadFamiliesAndOwnership()
		{
			EnsureMockDataInitialized();
			try { return QueryTable("SELECT f.family_code, ISNULL(o.ownership_status, N'Registered') AS title_status, ISNULL(o.deed_reference, N'Pending Deed') AS legal_docs, f.family_name, ISNULL(f.phone, N'N/A') AS contact_no FROM dbo.families f LEFT JOIN dbo.plot_ownerships o ON f.family_id = o.family_id ORDER BY f.family_id DESC;"); }
			catch { return _mockFamilies; }
		}

		public DataTable LoadMaintenanceRequests()
		{
			EnsureMockDataInitialized();
			try { return QueryTable("SELECT mr.request_code, wt.work_type_name, p.plot_code, CONVERT(VARCHAR(10), mr.date_requested, 101) AS date_req, N'Sanctuary Crew' AS staff, mp.priority_name, ms.status_name FROM dbo.maintenance_requests mr INNER JOIN dbo.work_types wt ON mr.work_type_id = wt.work_type_id INNER JOIN dbo.burial_plots p ON mr.plot_id = p.plot_id INNER JOIN dbo.maintenance_priorities mp ON mr.priority_id = mp.priority_id INNER JOIN dbo.maintenance_statuses ms ON mr.status_id = ms.status_id ORDER BY mr.request_id DESC;"); }
			catch { return _mockMaintenance; }
		}	
		public DataTable LoadAuditLogs() => QueryTable("SELECT TOP 50 CONVERT(VARCHAR(19), a.created_at, 120) AS timestamp, ISNULL(u.first_name + N' ' + u.last_name, N'System') AS employee, a.action_type, a.table_name, a.record_key, a.action_details FROM dbo.audit_logs a LEFT JOIN dbo.app_users u ON u.user_id = a.user_id ORDER BY a.audit_id DESC");

		public DataTable LoadDashboardRecentRecords()
		{
			DataTable plots = LoadPlotInventory();
			DataTable recent = new DataTable();
			recent.Columns.Add("record_date");
			recent.Columns.Add("actor_name");
			recent.Columns.Add("record_type");
			recent.Columns.Add("status_label");
			recent.Columns.Add("action_text");
			recent.Columns.Add("plot_code");
			recent.Columns.Add("section_grid");
			recent.Columns.Add("classification_name");
			recent.Columns.Add("current_status");
			recent.Columns.Add("occupant_owner");
			recent.Columns.Add("occupant_name");
			recent.Columns.Add("owner_family");
			recent.Columns.Add("plot_valuation");
			recent.Columns.Add("plot_notes");

			foreach (DataRow plot in plots.Rows.Cast<DataRow>().Reverse().Take(5))
			{
				string code = GetPlotValue(plot, "plot_code", "plot_id");
				string status = GetPlotValue(plot, "current_status", "status");
				string occupant = GetPlotValue(plot, "occupant_owner", "occupant", "owner");
				string occupantName = GetPlotValue(plot, "occupant_name");
				if (string.IsNullOrWhiteSpace(occupant) || occupant == "—")
					occupant = status.Equals("Available", StringComparison.OrdinalIgnoreCase) ? "Available Plot" : code;
				string notes = GetPlotValue(plot, "plot_notes", "field_notes", "plot_note", "notes");
				string ownerFamily = GetPlotValue(plot, "owner_family");
				string recordDate = GetPlotValue(plot, "registered_date", "date_registered_at", "created_at");
				if (string.IsNullOrWhiteSpace(recordDate)) recordDate = "—";

				recent.Rows.Add(
					recordDate,
					occupant,
					GetPlotValue(plot, "classification_name", "classification", "plot_type"),
					status,
					"View →",
					code,
					GetPlotValue(plot, "section_grid", "section", "section_name"),
					GetPlotValue(plot, "classification_name", "classification", "plot_type"),
					status,
					occupant,
					occupantName,
					ownerFamily,
					GetPlotValue(plot, "plot_valuation", "official_price", "price"),
					notes);
			}

			return recent;
		}

		private static string GetPlotValue(DataRow row, params string[] columnNames)
		{
			foreach (string columnName in columnNames)
				if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
					return Convert.ToString(row[columnName]);
			return string.Empty;
		}

		public DataTable GetAvailablePlots() => QueryTable("SELECT p.plot_id, p.plot_code + N' — ' + c.classification_name AS display_text, p.official_price FROM dbo.plots p INNER JOIN dbo.plot_statuses s ON s.plot_status_id = p.plot_status_id INNER JOIN dbo.plot_classifications c ON c.classification_id = p.classification_id WHERE s.status_name = N'Available' ORDER BY p.plot_code");
		public DataTable GetAllPlotsLookup() => QueryTable("SELECT plot_id, plot_code + N' (' + ISNULL(grid_position, N'-') + N')' AS display_text FROM dbo.plots ORDER BY plot_code");
		public DataTable GetPaymentMethodsLookup() => QueryTable("SELECT payment_method_id, method_name FROM dbo.payment_methods ORDER BY payment_method_id");
		public DataTable GetSectionsLookup()
		{
			DataTable configuredSections = QueryTable("SELECT section_id, section_name FROM dbo.cemetery_sections ORDER BY section_name");
			string[] sectionChoices =
			{
				"Section A - St. Gabriel (Lawn Lots)",
				"Section B - St. Michael (Family Estates)",
				"Section C - St. Raphael (Columbarium)",
				"Section D - Holy Cross (Garden Circle)"
			};
			DataTable choices = new DataTable();
			choices.Columns.Add("section_id", typeof(int));
			choices.Columns.Add("section_name", typeof(string));

			for (int i = 0; i < sectionChoices.Length; i++)
			{
				string prefix = sectionChoices[i].Substring(0, 9);
				DataRow match = configuredSections.AsEnumerable().FirstOrDefault(row =>
					row["section_name"].ToString().StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
				choices.Rows.Add(match == null ? DBNull.Value : match["section_id"], sectionChoices[i]);
			}

			return choices;
		}

		public DataTable GetClassificationsLookup() => QueryTable("SELECT classification_id, classification_name FROM dbo.plot_classifications ORDER BY classification_id");
		public DataTable GetPlotStatusesLookup() => QueryTable("SELECT status_name FROM dbo.plot_statuses WHERE status_name IN (N'Available', N'Reserved', N'Occupied') ORDER BY CASE status_name WHEN N'Available' THEN 1 WHEN N'Reserved' THEN 2 WHEN N'Occupied' THEN 3 END");
		public DataTable GetWorkTypesLookup() => QueryTable("SELECT work_type_id, work_type_name FROM dbo.maintenance_work_types ORDER BY work_type_id");
		public DataTable GetPrioritiesLookup() => QueryTable("SELECT priority_id, priority_name FROM dbo.maintenance_priorities ORDER BY priority_id");

		public void AddGraveClassification(string name, string dimensions, string capacity, decimal price, bool active, string description, string deed, string cadastralClass, string laws, string trust, string transferability, string intermentRights)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				using (SqlTransaction tx = conn.BeginTransaction())
				{
					try
					{
						DataTable schema;
						using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT TOP 0 * FROM dbo.plot_classifications", conn))
						{
							adapter.SelectCommand.Transaction = tx;
							schema = new DataTable();
							adapter.Fill(schema);
						}

						List<Tuple<string, object>> values = new List<Tuple<string, object>>();
						AddClassificationValue(values, schema, new[] { "classification_name", "name" }, "classification name", name);
						AddClassificationValue(values, schema, new[] { "standard_dimensions", "dimensions", "plot_dimensions" }, "standard dimensions", dimensions);
						AddClassificationValue(values, schema, new[] { "interment_capacity", "capacity" }, "interment capacity", capacity);
						AddClassificationValue(values, schema, new[] { "official_price", "price" }, "official price", price);
						AddClassificationValue(values, schema, new[] { "is_active" }, "inventory status", active);
						AddClassificationValue(values, schema, new[] { "inventory_status", "classification_status", "status" }, "inventory status", active ? "Active" : "Inactive", false);
						AddClassificationValue(values, schema, new[] { "description", "description_and_entitlements", "entitlements" }, "description and entitlements", description);
						AddClassificationValue(values, schema, new[] { "legal_deed", "deed_title_instrument", "deed_reference" }, "legal deed/title instrument", deed);
						AddClassificationValue(values, schema, new[] { "cadastral_classification", "land_classification" }, "cadastral land classification", cadastralClass);
						AddClassificationValue(values, schema, new[] { "governing_laws", "regulatory_laws" }, "governing regulatory laws", laws);
						AddClassificationValue(values, schema, new[] { "perpetual_care_trust", "care_trust_guarantee", "trust_guarantee" }, "perpetual care trust guarantee", trust);
						AddClassificationValue(values, schema, new[] { "transferability", "inheritance_terms" }, "transferability and inheritance", transferability);
						AddClassificationValue(values, schema, new[] { "interment_rights", "monument_rights" }, "interment and monument rights", intermentRights);

						string columnList = string.Join(", ", values.Select(v => "[" + v.Item1 + "]"));
						string parameterList = string.Join(", ", Enumerable.Range(0, values.Count).Select(i => "@value" + i));
						using (SqlCommand command = new SqlCommand("INSERT INTO dbo.plot_classifications (" + columnList + ") VALUES (" + parameterList + ")", conn, tx))
						{
							for (int i = 0; i < values.Count; i++) command.Parameters.AddWithValue("@value" + i, values[i].Item2 ?? DBNull.Value);
							command.ExecuteNonQuery();
						}

						WriteAuditLog(conn, tx, "INSERT", "plot_classifications", name, "Added grave classification " + name.Trim());
						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		private static void AddClassificationValue(List<Tuple<string, object>> values, DataTable schema, string[] possibleColumns, string fieldName, object value, bool required = true)
		{
			DataColumn column = schema.Columns.Cast<DataColumn>().FirstOrDefault(c => possibleColumns.Any(name => name.Equals(c.ColumnName, StringComparison.OrdinalIgnoreCase)));
			if (column == null)
			{
				if (required) throw new InvalidOperationException("The database schema does not contain a column for " + fieldName + ". No classification was saved.");
				return;
			}
			values.Add(Tuple.Create(column.ColumnName, value));
		}

		public DataRow LoadDashboardSummary()
		{
			DataTable dt = QueryTable("SELECT * FROM dbo.vw_dashboard_summary");
			return dt.Rows.Count > 0 ? dt.Rows[0] : null;
		}

		public void UpdateClassificationDetails(string classificationName, decimal basePrice, string dimension, string legalTerms)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				string sql = @"
                    UPDATE dbo.plot_classifications
                    SET base_price = @price, standard_dimension = @dim
                    WHERE classification_name LIKE @name + N'%'";
				using (SqlCommand cmd = new SqlCommand(sql, conn))
				{
					cmd.Parameters.AddWithValue("@price", basePrice);
					cmd.Parameters.AddWithValue("@dim", string.IsNullOrWhiteSpace(dimension) ? "1.0m x 2.44m" : dimension.Trim());
					cmd.Parameters.AddWithValue("@name", classificationName.Trim());
					cmd.ExecuteNonQuery();
				}
				WriteAuditLog(conn, null, "UPDATE", "plot_classifications", classificationName, $"Updated price/terms: {legalTerms}");
			}
		}

		public void AuthorizeNewEmployee(string empNo, string firstName, string lastName, string email, string department, string roleName, string passcode)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				SqlTransaction tx = conn.BeginTransaction();
				try
				{
					string sql = @"
                        DECLARE @RoleID INT = (SELECT TOP 1 role_id FROM dbo.app_roles WHERE role_name = @role);
                        INSERT INTO dbo.app_users (role_id, username, first_name, last_name, email, password_hash, is_active)
                        VALUES (ISNULL(@RoleID, 2), @empNo, @fn, @ln, @email, HASHBYTES('SHA2_256', CAST(@pass AS NVARCHAR(100))), 1);
                        DECLARE @UID INT = SCOPE_IDENTITY();
                        INSERT INTO dbo.staff_profiles (user_id, employee_no, department_name, position_title)
                        VALUES (@UID, @empNo, @dept, @role);";
					using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
					{
						cmd.Parameters.AddWithValue("@role", roleName);
						cmd.Parameters.AddWithValue("@empNo", empNo.Trim().ToUpper());
						cmd.Parameters.AddWithValue("@fn", firstName.Trim());
						cmd.Parameters.AddWithValue("@ln", lastName.Trim());
						cmd.Parameters.AddWithValue("@email", email.Trim());
						cmd.Parameters.AddWithValue("@pass", passcode.Trim());
						cmd.Parameters.AddWithValue("@dept", string.IsNullOrWhiteSpace(department) ? "Sanctuary Operations" : department.Trim());
						cmd.ExecuteNonQuery();
					}
					WriteAuditLog(conn, tx, "INSERT", "app_users", empNo, $"Authorized employee {empNo} ({roleName})");
					tx.Commit();
				}
				catch { tx.Rollback(); throw; }
			}
		}

		public void DeactivateEmployee(string employeeNo)
		{
			if (employeeNo.Equals(CurrentEmployeeNo, StringComparison.OrdinalIgnoreCase))
				throw new InvalidOperationException("You cannot deactivate your own currently signed-in account.");

			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				string sql = @"
                    UPDATE u
                    SET u.is_active = 0
                    FROM dbo.app_users u
                    INNER JOIN dbo.staff_profiles sp ON sp.user_id = u.user_id
                    WHERE sp.employee_no = @empNo;";
				using (SqlCommand cmd = new SqlCommand(sql, conn))
				{
					cmd.Parameters.AddWithValue("@empNo", employeeNo.Trim());
					cmd.ExecuteNonQuery();
				}
				WriteAuditLog(conn, null, "UPDATE", "app_users", employeeNo, $"Deactivated/revoked employee access for {employeeNo}");
			}
		}

		public string ExportSummaryCsvReport(string filePath)
		{
			DataTable plots = LoadPlotInventory();
			DataTable payments = LoadPaymentLedger();
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("TAHANAN MEMORIAL PARK MANAGEMENT REPORT");
			sb.AppendLine($"Generated By:,{CurrentEmployeeName} ({CurrentUserRole}),Date:,{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
			sb.AppendLine();
			sb.AppendLine("Plot Code,Section & Grid,Classification,Status,Owner,Official Price");
			foreach (DataRow r in plots.Rows)
				sb.AppendLine($"\"{r[0]}\",\"{r[1]}\",\"{r[2]}\",\"{r[3]}\",\"{r[4]}\",\"{r[5]}\"");

			sb.AppendLine();
			sb.AppendLine("Transaction ID,Payer Name,Plot Code,Amount,Method,Date,Status");
			foreach (DataRow r in payments.Rows)
				sb.AppendLine($"\"{r[0]}\",\"{r[1]}\",\"{r[2]}\",\"{r[3]}\",\"{r[4]}\",\"{r[5]}\",\"{r[6]}\"");

			File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				WriteAuditLog(conn, null, "EXPORT", "reports", Path.GetFileName(filePath), "Exported TAHANAN CSV summary report.");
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
