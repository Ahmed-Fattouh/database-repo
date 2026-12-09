
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ResaleTrust.Buyer
{
    public class LoginForm : Form
    {
        private readonly Panel leftPanel = new Panel();
        private readonly Panel loginCard = new Panel();

        private readonly TextBox txtEmail = new TextBox();
        private readonly TextBox txtPassword = new TextBox();

        private readonly CheckBox chkShowPassword = new CheckBox();

        private readonly Button btnLogin = new Button();
        private readonly Button btnSignUp = new Button();

        public LoginForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Form settings

            Text = "ResaleTrust - Login";
            StartPosition = FormStartPosition.CenterScreen;

            ClientSize = new Size(980, 560);

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            BackColor = Color.FromArgb(20, 20, 30);
            Font = new Font("Segoe UI", 10);

            // Left panel

            leftPanel.SetBounds(0, 0, 430, 560);

            leftPanel.Paint += LeftPanel_Paint;

            Controls.Add(leftPanel);

            // Brand name

            Label lblBrand = new Label()
            {
                Text = "ResaleTrust",
                Font = new Font("Segoe UI", 27, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(40, 45)
            };

            leftPanel.Controls.Add(lblBrand);

            // Main heading

            Label lblHeading = new Label()
            {
                Text = "Find your next\nconcert.",
                Font = new Font("Segoe UI", 29, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(40, 155)
            };

            leftPanel.Controls.Add(lblHeading);

            // Description

            Label lblDescription = new Label()
            {
                Text = "Buy and resell concert tickets.",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(210, 200, 235),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(44, 275)
            };

            leftPanel.Controls.Add(lblDescription);

            // Footer

            Label lblFooter = new Label()
            {
                Text = "LIVE MUSIC. REAL TICKETS.",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(190, 175, 225),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(44, 505)
            };

            leftPanel.Controls.Add(lblFooter);

            // Login card

            loginCard.SetBounds(505, 65, 390, 430);

            loginCard.BackColor = Color.White;

            Controls.Add(loginCard);

            // Welcome heading

            Label lblWelcome = new Label()
            {
                Text = "Sign in",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 25, 40),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(35, 25)
            };

            loginCard.Controls.Add(lblWelcome);

            Label lblWelcomeText = new Label()
            {
                Text = "Welcome back.",
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(40, 78)
            };

            loginCard.Controls.Add(lblWelcomeText);

            // Email

            Label lblEmail = new Label()
            {
                Text = "Email",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 60),
                AutoSize = true,
                Location = new Point(40, 120)
            };

            loginCard.Controls.Add(lblEmail);

            txtEmail.Name = "txtEmail";
            txtEmail.SetBounds(40, 145, 305, 32);
            txtEmail.Font = new Font("Segoe UI", 12);
            txtEmail.PlaceholderText = "Enter your email";
            txtEmail.BorderStyle = BorderStyle.FixedSingle;

            loginCard.Controls.Add(txtEmail);

            // Password

            Label lblPassword = new Label()
            {
                Text = "Password",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 60),
                AutoSize = true,
                Location = new Point(40, 195)
            };

            loginCard.Controls.Add(lblPassword);

            txtPassword.Name = "txtPassword";
            txtPassword.SetBounds(40, 220, 305, 32);
            txtPassword.Font = new Font("Segoe UI", 12);
            txtPassword.PlaceholderText = "Enter your password";

            txtPassword.UseSystemPasswordChar = true;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;

            loginCard.Controls.Add(txtPassword);

            // Show password

            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Show password";

            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(40, 265);

            chkShowPassword.ForeColor = Color.FromArgb(75, 75, 90);

            chkShowPassword.CheckedChanged +=
                ChkShowPassword_CheckedChanged;

            loginCard.Controls.Add(chkShowPassword);

            // Login button

            btnLogin.Name = "btnLogin";
            btnLogin.Text = "Login";
            btnLogin.SetBounds(40, 310, 305, 42);

            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            btnLogin.BackColor = Color.FromArgb(117, 88, 237);
            btnLogin.ForeColor = Color.White;

            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;

            btnLogin.Cursor = Cursors.Hand;

            btnLogin.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(95, 65, 215);

            btnLogin.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(80, 50, 190);

            loginCard.Controls.Add(btnLogin);

            btnLogin.Click += BtnLogin_Click;
            AcceptButton = btnLogin;


            // Create account button

            btnSignUp.Name = "btnSignUp";
            btnSignUp.Text = "Create account";

            btnSignUp.SetBounds(40, 365, 305, 40);

            btnSignUp.Font = new Font("Segoe UI", 10);

            btnSignUp.BackColor = Color.White;
            btnSignUp.ForeColor = Color.FromArgb(117, 88, 237);

            btnSignUp.FlatStyle = FlatStyle.Flat;

            btnSignUp.FlatAppearance.BorderColor =
                Color.FromArgb(117, 88, 237);

            btnSignUp.FlatAppearance.BorderSize = 1;

            btnSignUp.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(240, 235, 255);

            btnSignUp.Cursor = Cursors.Hand;

            loginCard.Controls.Add(btnSignUp);

            btnSignUp.Click += (s, e) =>
            {
                using var signUp = new SignUpForm();
                signUp.ShowDialog(this);
            };
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            if (email == "" || password == "")
            {
                MessageBox.Show("Please enter your email and password.");
                return;
            }

            try
            {
                using var con = Database.GetConnection();
                con.Open();

                string query = @"
            SELECT UserID, FullName, PasswordHash,
                   Role, AccountStatus
            FROM dbo.users
            WHERE Email = @Email";

                using var cmd =
                    new Microsoft.Data.SqlClient.SqlCommand(query, con);

                cmd.Parameters.Add(
                    "@Email", System.Data.SqlDbType.NVarChar, 255
                ).Value = email;

                using var reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    MessageBox.Show("Invalid email or password.");
                    return;
                }

                string hash = reader["PasswordHash"].ToString()!;

                if (!PasswordHelper.VerifyPassword(password, hash))
                {
                    MessageBox.Show("Invalid email or password.");
                    return;
                }

                if (reader["AccountStatus"].ToString() != "Active")
                {
                    MessageBox.Show("Your account is not active.");
                    return;
                }

                if (reader["Role"].ToString() != "Buyer")
                {
                    MessageBox.Show("This login is for buyers only.");
                    return;
                }

                int userID = Convert.ToInt32(reader["UserID"]);
                string fullName = reader["FullName"].ToString()!;

                reader.Close();
                con.Close();

                txtPassword.Clear();
                chkShowPassword.Checked = false;

                using var dashboard =
                    new BuyerDashboard(userID, fullName);

                Hide();

                try
                {
                    dashboard.ShowDialog();
                }
                finally
                {
                    Show();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("Unable to sign in.");
            }
        }








        private void LeftPanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Gradient background

            using LinearGradientBrush background =
                new LinearGradientBrush(
                    leftPanel.ClientRectangle,
                    Color.FromArgb(65, 40, 140),
                    Color.FromArgb(24, 20, 48),
                    135f);

            g.FillRectangle(background, leftPanel.ClientRectangle);

            // Decorative circles

            using SolidBrush circleBrush =
                new SolidBrush(Color.FromArgb(15, 255, 255, 255));

            g.FillEllipse(circleBrush, 290, -80, 220, 220);
            g.FillEllipse(circleBrush, -100, 340, 230, 230);

            // Audio waveform

            using SolidBrush waveBrush =
                new SolidBrush(Color.FromArgb(180, 150, 120, 255));

            int centerY = 410;

            for (int i = 0; i < 44; i++)
            {
                int height = 8 + (int)(
                    Math.Abs(
                        Math.Sin(i * 1.6) *
                        Math.Sin(i * 0.14)
                    ) * 110
                );

                int x = 40 + i * 8;
                int y = centerY - height / 2;

                g.FillRectangle(
                    waveBrush,
                    x,
                    y,
                    4,
                    height
                );
            }
        }

        private void ChkShowPassword_CheckedChanged(
            object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;
        }
    }
}
