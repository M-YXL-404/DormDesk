using System;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace VP_PRJCT
{
    public class LoginForm : Form
    {
        private readonly TextBox _txtUser = new TextBox { Font = new Font("Segoe UI", 10.5f), Width = 280 };
        private readonly TextBox _txtPass = new TextBox { Font = new Font("Segoe UI", 10.5f), Width = 280, UseSystemPasswordChar = true };

        public LoginForm()
        {
            Text = "Dormitory System — Sign In";
            Size = new Size(420, 360);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Sidebar;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            var icoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "business.ico");
            if (File.Exists(icoPath)) Icon = new Icon(icoPath);

            var card = new Panel
            {
                BackColor = Theme.Card,
                Size = new Size(340, 260),
                Location = new Point(32, 30)
            };

            var title = new Label { Text = "DormDesk", Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = Theme.TextDark, Location = new Point(24, 20), AutoSize = true };
            var lblU = new Label { Text = "Username", ForeColor = Theme.TextMuted, Location = new Point(24, 68), AutoSize = true };
            _txtUser.Location = new Point(24, 88);
            _txtUser.Text = "admin";

            var lblP = new Label { Text = "Password", ForeColor = Theme.TextMuted, Location = new Point(24, 126), AutoSize = true };
            _txtPass.Location = new Point(24, 146);

            var btnLogin = Theme.MakePrimaryButton("Sign In", 280, 40);
            btnLogin.Location = new Point(24, 194);
            btnLogin.Click += BtnLogin_Click;

            card.Controls.AddRange(new Control[] { title, lblU, _txtUser, lblP, _txtPass, btnLogin });
            Controls.Add(card);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Database.OpenConnection())
                using (var cmd = new SQLiteCommand(
                    "SELECT Id, PasswordHash, Role, FullName FROM Users WHERE Username = @u AND IsActive = 1;", conn))
                {
                    cmd.Parameters.AddWithValue("@u", _txtUser.Text.Trim());
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read() || !Database.VerifyPassword(_txtPass.Text, reader.GetString(1)))
                        {
                            MessageBox.Show("Invalid username or password.", "Auth Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string role = reader.GetString(2);
                        string fullName = reader.GetString(3);
                        int userId = reader.GetInt32(0);

                        Hide();
                        using (var main = new MainShellForm(userId, fullName, role))
                        {
                            main.ShowDialog();
                        }
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}