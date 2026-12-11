using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class ucReservations : UserControl
    {
        public ucReservations()
        {
            InitializeComponent();
            cmbResStatusFilter.Items.AddRange(new object[] { "All", "Pending", "Confirmed", "Cancelled", "Expired" });
            cmbResStatusFilter.SelectedIndex = 0;

            btnAddReservation.Click += (s, e) =>
            {
                using (frmAddReservation modal = new frmAddReservation())
                {
                    if (modal.ShowDialog() == DialogResult.OK) LoadReservations();
                }
            };
            txtSearchReservation.TextChanged += (s, e) => LoadReservations();
            cmbResStatusFilter.SelectedIndexChanged += (s, e) => LoadReservations();
            LoadReservations();
        }

        public void LoadReservations()
        {
            lblTotalBookings.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.reservations").ToString();
            lblPendingBookings.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.reservations r JOIN dbo.reservation_statuses rs ON r.reservation_status_id=rs.reservation_status_id WHERE rs.status_name='Pending'").ToString();
            lblConfirmedBookings.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.reservations r JOIN dbo.reservation_statuses rs ON r.reservation_status_id=rs.reservation_status_id WHERE rs.status_name='Confirmed'").ToString();
            lblCancelledBookings.Text = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.reservations r JOIN dbo.reservation_statuses rs ON r.reservation_status_id=rs.reservation_status_id WHERE rs.status_name IN ('Cancelled','Expired')").ToString();

            string status = cmbResStatusFilter.SelectedItem?.ToString() ?? "All";
            string sql = @"
                SELECT r.reservation_code AS [Reservation ID],
                       r.applicant_full_name AS [Applicant Name],
                       CONCAT(p.plot_code, ' (', s.section_name, ')') AS [Plot & Section],
                       r.contact_phone AS [Contact],
                       FORMAT(r.reserved_at, 'MMM dd, yyyy') AS [Reserved On],
                       FORMAT(r.expiration_date, 'MMM dd, yyyy') AS [Expiration Date],
                       FORMAT(r.initial_deposit_required, 'N2') AS [Deposit (PHP)],
                       rs.status_name AS [Status]
                FROM dbo.reservations r
                INNER JOIN dbo.plots p ON r.plot_id = p.plot_id
                INNER JOIN dbo.cemetery_sections s ON p.section_id = s.section_id
                INNER JOIN dbo.reservation_statuses rs ON r.reservation_status_id = rs.reservation_status_id
                WHERE (@st = 'All' OR rs.status_name = @st)
                  AND (r.applicant_full_name LIKE @q OR r.reservation_code LIKE @q OR p.plot_code LIKE @q)
                ORDER BY r.reserved_at DESC";

            dgvReservations.DataSource = DbHelper.GetTable(sql,
                new SqlParameter("@st", status),
                new SqlParameter("@q", "%" + txtSearchReservation.Text.Trim() + "%"));
        }
    }
}
