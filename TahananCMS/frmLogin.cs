using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class frmLogin : Form
    {
        private string currentRole = "STAFF";
        private Control switchLabel;

        public frmLogin()
        {
            InitializeComponent();

            // Mask password as **** in Guna2TextBox
            txtPasscode.UseSystemPasswordChar = false;
            txtPasscode.PasswordChar = '*';

            switchLabel = GetAllControls(this).FirstOrDefault(c => c.Text.Contains("Switch to"));
            if (switchLabel != null)
            {
                switchLabel.Cursor = Cursors.Hand;
                switchLabel.Click += SwitchRole_Click;
            }

            btnSignIn.Click += BtnSignIn_Click;
        }

        private IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                yield return c;
                foreach (Control child in GetAllControls(c))
                    yield return child;
            }
        }

        private void SwitchRole_Click(object sender, EventArgs e)
        {
            if (currentRole == "STAFF")
            {
                currentRole = "ADMIN";
                lblSignInHeader.Text = "Admin Sign In";
                if (switchLabel != null) switchLabel.Text = "Switch to Staff Sign In";
            }
            else
            {
                currentRole = "STAFF";
                lblSignInHeader.Text = "Staff Sign In";
                if (switchLabel != null) switchLabel.Text = "Switch to Admin Sign In";
            }
        }

        private void BtnSignIn_Click(object sender, EventArgs e)
        {
            string empId = txtEmpID.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass = txtPasscode.Text.Trim();

            if (string.IsNullOrEmpty(empId) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter Employee ID, Work Email, and Passcode.", "Required Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = @"
                    SELECT u.user_id, r.role_name
                    FROM dbo.app_users u
                    INNER JOIN dbo.app_roles r ON u.role_id = r.role_id
                    WHERE u.username = @empId 
                      AND u.email = @email 
                      AND u.password_hash = HASHBYTES('SHA2_256', @pass)
                      AND u.is_active = 1";

                DataTable dt = DbHelper.GetTable(sql,
                    new SqlParameter("@empId", empId),
                    new SqlParameter("@email", email),
                    new SqlParameter("@pass", SqlDbType.NVarChar, 100) { Value = pass }
                );

                if (dt.Rows.Count > 0)
                {
                    string dbRole = dt.Rows[0]["role_name"].ToString();

                    if (currentRole == "ADMIN" && dbRole != "Administrator")
                    {
                        MessageBox.Show("This account does not have Administrator privileges. Please use Staff Sign In.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (currentRole == "STAFF" && dbRole == "Administrator")
                    {
                        MessageBox.Show("Administrator accounts must sign in through the Admin portal. Click 'Switch to Admin Sign In'.", "Role Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Form1 mainForm = new Form1(currentRole, email);
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Employee ID, Work Email, or Passcode.", "Employee Allowlist Enforced", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
