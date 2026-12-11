using System;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class ucSettings : UserControl
    {
        public static int ReservationExpiryDays = 90;
        public static int RecordsPerPage = 25;

        public ucSettings()
        {
            InitializeComponent();

            btnSaveChangesGS.Click += (s, e) => MessageBox.Show("General settings saved!", "Settings Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnSaveChangesUP.Click += (s, e) => MessageBox.Show("User profile updated!", "Profile Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnSaveChangesAM.Click += (s, e) => MessageBox.Show("Account management settings saved!", "Account Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnSaveChangesN.Click += (s, e) => MessageBox.Show("Notification alert preferences updated!", "Notifications Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Tab 5: System Preferences Save Button (guna2Button9)
            guna2Button9.Click += (s, e) =>
            {
                ReservationExpiryDays = (int)numResExpiryDays.Value;
                RecordsPerPage = (int)numRecordsPerPage.Value;
                MessageBox.Show($"System preferences saved!\nDefault Reservation Hold: {ReservationExpiryDays} days.", "Preferences Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
        }
    }
}
