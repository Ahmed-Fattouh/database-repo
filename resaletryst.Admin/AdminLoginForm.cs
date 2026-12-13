using System;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace resaletryst.Admin
{
    public partial class AdminLoginForm : Form
    {
        Controller controllerObj;

        public AdminLoginForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //string correctHash = PasswordHelper.HashPassword("admin123");
            //controllerObj.ChangeAdminPassword(1, correctHash);
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter both email and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = controllerObj.AdminLogin(textBox1.Text.Trim());

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Admin account not found.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string storedHash = dt.Rows[0]["PasswordHash"].ToString();
            if (!PasswordHelper.VerifyPassword(textBox2.Text, storedHash))
            {
                MessageBox.Show("Incorrect password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string status = dt.Rows[0]["AccountStatus"].ToString();
            if (status != "Active")
            {
                MessageBox.Show("Your admin account is suspended or inactive.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int adminId = Convert.ToInt32(dt.Rows[0]["UserID"]);
            string adminName = dt.Rows[0]["FullName"].ToString();

            AdminDashboard dash = new AdminDashboard(adminId, adminName);
            dash.Show();
            this.Hide();
        }
    }
}