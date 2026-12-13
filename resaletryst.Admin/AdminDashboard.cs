using System;
using System.Windows.Forms;

namespace resaletryst.Admin
{
    public partial class AdminDashboard : Form
    {
        Controller controllerObj;
        int currentAdminId;
        string currentAdminName;

        public AdminDashboard()
        {
            InitializeComponent();
            controllerObj = new Controller();
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
        }

        public AdminDashboard(int adminId, string adminName) : this()
        {
            currentAdminId = adminId;
            currentAdminName = adminName;
            label1.Text = "Welcome, " + currentAdminName;
            LoadAllTables();
        }

        private void LoadAllTables()
        {
            try
            {
                dataGridView1.DataSource = controllerObj.SelectAllUsers();
                dataGridView2.DataSource = controllerObj.SelectMarkupViolations();
                dataGridView3.DataSource = controllerObj.SelectAllTickets();
                dataGridView4.DataSource = controllerObj.SelectOpenDisputes();
                dataGridView6.DataSource = controllerObj.SelectFeeSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        // Logout
        private void button1_Click(object sender, EventArgs e)
        {
            new AdminLoginForm().Show();
            this.Close();
        }

        // Refresh Users
        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllUsers();
        }

        // Activate User
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) { MessageBox.Show("Select a user row first."); return; }
            int userId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["UserID"].Value);
            if (controllerObj.UpdateUserStatus(userId, "Active") > 0)
            {
                MessageBox.Show("User activated!");
                dataGridView1.DataSource = controllerObj.SelectAllUsers();
            }
        }

        // Suspend User
        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) { MessageBox.Show("Select a user row first."); return; }
            int userId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["UserID"].Value);
            if (controllerObj.UpdateUserStatus(userId, "Suspended") > 0)
            {
                MessageBox.Show("User suspended!");
                dataGridView1.DataSource = controllerObj.SelectAllUsers();
            }
        }

        // Create Staff
        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please fill all fields."); return;
            }
            string hash = PasswordHelper.HashPassword(textBox3.Text);
            if (controllerObj.CreateStaffAccount(textBox1.Text.Trim(), textBox2.Text.Trim(), hash, comboBox1.SelectedItem.ToString()) > 0)
            {
                MessageBox.Show("Staff created!");
                textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
                dataGridView1.DataSource = controllerObj.SelectAllUsers();
            }
        }

        // Update Admin Password
        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox4.Text)) { MessageBox.Show("Enter new password."); return; }
            string newHash = PasswordHelper.HashPassword(textBox4.Text);
            if (controllerObj.ChangeAdminPassword(currentAdminId, newHash) > 0)
            {
                MessageBox.Show("Password updated!");
                textBox4.Clear();
            }
        }

        // Refresh Violations
        private void button7_Click(object sender, EventArgs e)
        {
            dataGridView2.DataSource = controllerObj.SelectMarkupViolations();
        }

        // Refresh Tickets
        private void button8_Click(object sender, EventArgs e)
        {
            dataGridView3.DataSource = controllerObj.SelectAllTickets();
        }

        // Reissue Lost Barcode
        private void button9_Click(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count == 0) { MessageBox.Show("Select a ticket first."); return; }
            int ticketId = Convert.ToInt32(dataGridView3.SelectedRows[0].Cells["TicketID"].Value);
            string newBarcode = "RT-" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();

            if (controllerObj.ReissueTicketBarcode(ticketId, newBarcode) > 0)
            {
                MessageBox.Show("New Barcode: " + newBarcode);
                dataGridView3.DataSource = controllerObj.SelectAllTickets();
            }
        }

        // Refresh Disputes
        private void button10_Click(object sender, EventArgs e)
        {
            dataGridView4.DataSource = controllerObj.SelectOpenDisputes();
        }

        // Release to Seller
        private void button11_Click(object sender, EventArgs e)
        {
            ResolveDisputeAction("Released");
        }

        // Refund Buyer
        private void button12_Click(object sender, EventArgs e)
        {
            ResolveDisputeAction("Refunded");
        }

        private void ResolveDisputeAction(string escrowAction)
        {
            if (dataGridView4.SelectedRows.Count == 0) { MessageBox.Show("Select a dispute first."); return; }
            if (string.IsNullOrWhiteSpace(textBox5.Text)) { MessageBox.Show("Enter resolution note."); return; }

            int disputeId = Convert.ToInt32(dataGridView4.SelectedRows[0].Cells["DisputeID"].Value);
            int orderId = Convert.ToInt32(dataGridView4.SelectedRows[0].Cells["OrderID"].Value);

            if (controllerObj.ResolveDispute(disputeId, orderId, currentAdminId, textBox5.Text.Trim(), escrowAction) > 0)
            {
                MessageBox.Show("Dispute resolved (" + escrowAction + ")!");
                textBox5.Clear();
                dataGridView4.DataSource = controllerObj.SelectOpenDisputes();
            }
        }

        // Transfer Ownership
        private void button13_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox6.Text, out int ticketId) || !int.TryParse(textBox7.Text, out int newOwnerId))
            {
                MessageBox.Show("Enter valid numeric Ticket ID and New Owner ID."); return;
            }
            string newBarcode = "RT-" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();
            if (controllerObj.AdminTransferTicket(ticketId, newOwnerId, currentAdminId, newBarcode) > 0)
            {
                MessageBox.Show("Ownership transferred!");
                dataGridView5.DataSource = controllerObj.SelectTransferHistory(ticketId);
            }
        }

        // View Ticket History
        private void button14_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox6.Text, out int ticketId)) { MessageBox.Show("Enter a valid Ticket ID."); return; }
            dataGridView5.DataSource = controllerObj.SelectTransferHistory(ticketId);
        }

        // Refresh Fees
        private void button15_Click(object sender, EventArgs e)
        {
            dataGridView6.DataSource = controllerObj.SelectFeeSettings();
        }

        // Update Fee
        private void button16_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox8.Text, out double pct) || pct < 0 || pct > 100)
            {
                MessageBox.Show("Enter a valid percentage (0 - 100)."); return;
            }
            if (controllerObj.UpdatePlatformFee(comboBox2.SelectedItem.ToString(), pct, currentAdminId) > 0)
            {
                MessageBox.Show("Platform fee updated!");
                textBox8.Clear();
                dataGridView6.DataSource = controllerObj.SelectFeeSettings();
            }
        }

        // Generate Financial Report
        private void button17_Click(object sender, EventArgs e)
        {
            string start = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string end = dateTimePicker2.Value.AddDays(1).ToString("yyyy-MM-dd");
            dataGridView7.DataSource = controllerObj.GetFinancialSummary(start, end);
            double refunds = controllerObj.GetTotalRefunds(start, end);
            label14.Text = "Total Refunds in Period: $" + refunds.ToString("N2");
        }
    }
}