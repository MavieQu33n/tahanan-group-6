using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Data.SqlClient;

namespace CMS_TAHANAN.Patterns
{
	public class PlotSubsystem : IPlotSubsystem
	{
		private readonly string _connString;

		public PlotSubsystem(string connString)
		{
			_connString = connString;
		}

		public DataTable GetAllPlots()
		{
			string notesColumn = FindPlotNotesColumn();
			string notesSelect = notesColumn == null ? "CAST(N'' AS NVARCHAR(MAX))" : "COALESCE(p.[" + notesColumn + "], N'')";
			string sql = @"
				SELECT v.plot_code,
					   v.section_name + N' (' + ISNULL(v.grid_position, N'-') + N')' AS section_grid,
					   v.classification_name,
					   v.current_status,
					   N'—' AS occupant_owner,
					   N'' AS occupant_name,
					   N'₱' + FORMAT(v.official_price, 'N2') AS date_registered,
					   " + notesSelect + @" AS plot_notes,
					   N'' AS owner_family,
					   v.official_price AS plot_valuation
				FROM dbo.vw_plot_inventory v
				LEFT JOIN dbo.plots p ON p.plot_code = v.plot_code
				ORDER BY v.plot_code";

			using (SqlConnection conn = new SqlConnection(_connString))
			using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
			{
				DataTable dt = new DataTable();
				da.Fill(dt);
				foreach (DataRow row in dt.Rows)
				{
					string notes = Convert.ToString(row["plot_notes"]);
					string occupant = ReadPlotNoteValue(notes, "Occupant / Applicant Name:");
					string ownerFamily = ReadPlotNoteValue(notes, "Owner / Family Deed:");
					row["occupant_name"] = occupant;
					row["owner_family"] = ownerFamily;
					row["occupant_owner"] = string.Join(Environment.NewLine, new[] { occupant, ownerFamily }.Where(value => !string.IsNullOrWhiteSpace(value)));
					if (string.IsNullOrWhiteSpace(Convert.ToString(row["occupant_owner"]))) row["occupant_owner"] = "—";
				}
				return dt;
			}
		}

		private string FindPlotNotesColumn()
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			using (SqlDataAdapter da = new SqlDataAdapter("SELECT TOP 0 * FROM dbo.plots", conn))
			{
				DataTable schema = new DataTable();
				da.Fill(schema);
				string[] candidates = { "field_notes", "marker_specifications", "plot_notes", "notes" };
				foreach (string candidate in candidates)
					foreach (DataColumn column in schema.Columns)
						if (string.Equals(column.ColumnName, candidate, StringComparison.OrdinalIgnoreCase))
							return column.ColumnName;
			}
			return null;
		}

		private static string ReadPlotNoteValue(string notes, string label)
		{
			foreach (string line in (notes ?? string.Empty).Replace(((char)13).ToString(), string.Empty).Split(new[] { (char)10 }, StringSplitOptions.RemoveEmptyEntries))
			{
				if (line.StartsWith(label, StringComparison.OrdinalIgnoreCase))
					return line.Substring(label.Length).Trim();
			}
			return string.Empty;
		}


		public void ReservePlot(int plotId, string applicantName, string phone, string email, string remarks, int holdingDays, decimal deposit, int userId)
		{
			using (SqlConnection conn = new SqlConnection(_connString))
			{
				conn.Open();
				SqlTransaction tx = conn.BeginTransaction();
				try
				{
					string resCode = "RES-" + DateTime.Now.ToString("yyyyMMddHHmmss");
					DataTable schema;
					using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT TOP 0 * FROM dbo.reservations", conn))
					{
						adapter.SelectCommand.Transaction = tx;
						schema = new DataTable();
						adapter.Fill(schema);
					}

					string emailColumn = FindColumn(schema, "applicant_email", "email_address", "email");
					string remarksColumn = FindColumn(schema, "applicant_remarks", "remarks", "notes");
					if (!string.IsNullOrWhiteSpace(email) && emailColumn == null)
						throw new InvalidOperationException("The reservations table has no email column. Add an applicant_email column before saving an email address.");
					if (!string.IsNullOrWhiteSpace(remarks) && remarksColumn == null)
						throw new InvalidOperationException("The reservations table has no remarks column. Add an applicant_remarks column before saving remarks.");

					List<string> columns = new List<string> { "reservation_code", "plot_id", "applicant_full_name", "contact_phone", "expiration_date", "holding_period_days", "quoted_plot_price", "initial_deposit_required", "reservation_status_id", "created_by" };
					List<string> values = new List<string> { "@resCode", "@plotId", "@name", "@phone", "DATEADD(DAY, @days, CAST(GETDATE() AS DATE))", "@days", "(SELECT official_price FROM dbo.plots WHERE plot_id = @plotId)", "@deposit", "@PendID", "@userId" };
					if (emailColumn != null && !string.IsNullOrWhiteSpace(email)) { columns.Add("[" + emailColumn + "]"); values.Add("@email"); }
					if (remarksColumn != null && !string.IsNullOrWhiteSpace(remarks)) { columns.Add("[" + remarksColumn + "]"); values.Add("@remarks"); }

					string sql = @"
						DECLARE @AvailID TINYINT = (SELECT plot_status_id FROM dbo.plot_statuses WHERE status_name = N'Available');
						DECLARE @ResvID TINYINT = (SELECT plot_status_id FROM dbo.plot_statuses WHERE status_name = N'Reserved');
						DECLARE @PendID TINYINT = (SELECT reservation_status_id FROM dbo.reservation_statuses WHERE status_name = N'Pending');

						IF NOT EXISTS (SELECT 1 FROM dbo.plots WITH (UPDLOCK, HOLDLOCK) WHERE plot_id = @plotId AND plot_status_id = @AvailID)
							THROW 50001, 'Selected plot is no longer available.', 1;

						INSERT INTO dbo.reservations (" + string.Join(", ", columns) + ") VALUES (" + string.Join(", ", values) + @");

						UPDATE dbo.plots SET plot_status_id = @ResvID, updated_at = SYSDATETIME() WHERE plot_id = @plotId;

						INSERT INTO dbo.audit_logs (user_id, action_type, table_name, record_key, action_details, workstation_name)
						VALUES (@userId, 'INSERT', 'reservations', @resCode, 'Reserved plot via PlotSubsystem', @ws);";

					using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
					{
						cmd.Parameters.AddWithValue("@resCode", resCode);
						cmd.Parameters.AddWithValue("@plotId", plotId);
						cmd.Parameters.AddWithValue("@name", applicantName);
						cmd.Parameters.AddWithValue("@phone", phone);
						cmd.Parameters.AddWithValue("@days", holdingDays);
						cmd.Parameters.AddWithValue("@deposit", deposit);
						cmd.Parameters.AddWithValue("@userId", userId);
						cmd.Parameters.AddWithValue("@ws", Environment.MachineName);
						if (emailColumn != null && !string.IsNullOrWhiteSpace(email)) cmd.Parameters.AddWithValue("@email", email.Trim());
						if (remarksColumn != null && !string.IsNullOrWhiteSpace(remarks)) cmd.Parameters.AddWithValue("@remarks", remarks.Trim());
						cmd.ExecuteNonQuery();
					}
					tx.Commit();
				}
				catch
				{
					tx.Rollback();
					throw;
				}
			}
		}

		private static string FindColumn(DataTable schema, params string[] candidates)
		{
			foreach (string candidate in candidates)
				foreach (DataColumn column in schema.Columns)
					if (string.Equals(column.ColumnName, candidate, StringComparison.OrdinalIgnoreCase)) return column.ColumnName;
			return null;
		}
	}
}
