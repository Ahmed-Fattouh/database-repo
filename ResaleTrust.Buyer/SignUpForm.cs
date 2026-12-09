
using System;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ResaleTrust.Buyer
{
    public class SignUpForm : Form
    {
        private readonly TextBox txtName = new TextBox();
        private readonly TextBox txtEmail = new TextBox();
        private readonly TextBox txtPassword = new TextBox();
        private readonly TextBox txtConfirm = new TextBox();

        private readonly CheckBox chkShow = new CheckBox();

        private readonly Button btnCreate = new Button();
        private readonly Button btnBack = new Button();

        private readonly Color accent =
            Color.FromArgb(117, 88, 237);

        public SignUpForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Form settings

            Text = "ResaleTrust - Create Account";
            ClientSize = new Size(520, 620);
            StartPosition = FormStartPosition.CenterParent;

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            BackColor = Color.FromArgb(20, 20, 30);
            Font = new Font("Segoe UI", 10);

            // Main card

            Panel card = new Panel();

            card.SetBounds(35, 25, 450, 570);
            card.BackColor = Color.White;

            Controls.Add(card);

            // Brand name

            Label lblBrand = new Label()
            {
                Text = "ResaleTrust",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = accent,
                AutoSize = true,
                Location = new Point(35, 22)
            };

            card.Controls.Add(lblBrand);

            // Heading

            Label lblTitle = new Label()
            {
                Text = "Create account",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 25, 40),
                AutoSize = true,
                Location = new Point(32, 60)
            };

            card.Controls.Add(lblTitle);

            // Full name

            AddField(card, "Full name", txtName,
                "Enter your name", 125);

            txtName.Name = "txtName";
            txtName.MaxLength = 150;

            // Email

            AddField(card, "Email", txtEmail,
                "Enter your email", 205);

            txtEmail.Name = "txtEmail";
            txtEmail.MaxLength = 255;

            // Password

            AddField(card, "Password", txtPassword,
                "Enter your password", 285);

            txtPassword.Name = "txtPassword";
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 128;

            // Confirm password

            AddField(card, "Confirm password", txtConfirm,
                "Confirm your password", 365);

            txtConfirm.Name = "txtConfirm";
            txtConfirm.UseSystemPasswordChar = true;
            txtConfirm.MaxLength = 128;

            // Show passwords

            chkShow.Text = "Show passwords";
            chkShow.AutoSize = true;
            chkShow.Location = new Point(35, 432);

            chkShow.ForeColor =
                Color.FromArgb(75, 75, 90);

            chkShow.CheckedChanged += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar =
                    !chkShow.Checked;

                txtConfirm.UseSystemPasswordChar =
                    !chkShow.Checked;
            };

            card.Controls.Add(chkShow);

            // Create account button

            btnCreate.Text = "Create account";
            btnCreate.SetBounds(35, 465, 380, 42);

            btnCreate.BackColor = accent;
            btnCreate.ForeColor = Color.White;

            btnCreate.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.FlatAppearance.BorderSize = 0;

            btnCreate.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(95, 65, 215);

            btnCreate.Cursor = Cursors.Hand;
            btnCreate.Click += BtnCreate_Click;

            card.Controls.Add(btnCreate);

            // Back button

            btnBack.Text = "Back to login";
            btnBack.SetBounds(35, 518, 380, 35);

            btnBack.BackColor = Color.White;
            btnBack.ForeColor = accent;

            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderColor = accent;

            btnBack.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(240, 235, 255);

            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => Close();

            card.Controls.Add(btnBack);

            AcceptButton = btnCreate;
        }

        private void AddField(
            Panel card,
            string labelText,
            TextBox textBox,
            string placeholder,
            int y)
        {
            Label label = new Label()
            {
                Text = labelText,
                AutoSize = true,

                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold),

                ForeColor = Color.FromArgb(45, 45, 60),

                Location = new Point(35, y)
            };

            card.Controls.Add(label);

            textBox.SetBounds(35, y + 25, 380, 32);

            textBox.Font = new Font("Segoe UI", 12);
            textBox.PlaceholderText = placeholder;
            textBox.BorderStyle = BorderStyle.FixedSingle;

            card.Controls.Add(textBox);
        }

        private void BtnCreate_Click(
            object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            string email =
                txtEmail.Text.Trim().ToLowerInvariant();

            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            // Validate user input

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirm))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!MailAddress.TryCreate(email, out var address) ||
                address.Address != email)
            {
                MessageBox.Show("Please enter a valid email.");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show(
                    "Password must contain at least 8 characters."
                );

                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            // Save the account in the database

            try
            {
                string passwordHash =
                    PasswordHelper.HashPassword(password);

                using var con = Database.GetConnection();

                con.Open();

                string query = @"
                    INSERT INTO dbo.users
                    (FullName, Email, PasswordHash,
                     Role, AccountStatus)
                    VALUES
                    (@Name, @Email, @Password,
                     'Buyer', 'Active');";

                using var cmd = new SqlCommand(query, con);

                cmd.Parameters.Add(
                    "@Name", SqlDbType.NVarChar, 150
                ).Value = name;

                cmd.Parameters.Add(
                    "@Email", SqlDbType.NVarChar, 255
                ).Value = email;

                cmd.Parameters.Add(
                    "@Password", SqlDbType.NVarChar, 255
                ).Value = passwordHash;

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Account created successfully!",
                    "ResaleTrust",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Close();
            }
            catch (SqlException ex)
                when (ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show(
                    "This email is already registered."
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Unable to create the account. Please try again."
                );
            }
        }
    }
}
