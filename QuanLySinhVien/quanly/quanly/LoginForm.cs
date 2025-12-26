using System;
using System.Drawing;
using System.Windows.Forms;

namespace quanly
{
    public class LoginForm : Form
    {
        TextBox txtUser, txtPass;
        Button btnLogin, btnExit;
        Color primaryColor = Color.FromArgb(31, 30, 68);

        public LoginForm()
        {
            this.Text = "Đăng Nhập Hệ Thống";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None; 
            this.BackColor = Color.White;
            InitUI();
        }

        private void InitUI()
        {
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = primaryColor };
            Label lblLogo = new Label
            {
                Text = "🏫\nLOGIN SYSTEM",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            pnlTop.Controls.Add(lblLogo);

            Label lblUser = new Label { Text = "Tên đăng nhập:", Location = new Point(50, 150), AutoSize = true };
            txtUser = new TextBox { Location = new Point(50, 175), Width = 300, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle };
            txtUser.Text = "admin"; 

            Label lblPass = new Label { Text = "Mật khẩu:", Location = new Point(50, 220), AutoSize = true };
            txtPass = new TextBox
            {
                Location = new Point(50, 245),
                Width = 300,
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };
            txtPass.Text = "123"; 

            btnLogin = new Button
            {
                Text = "ĐĂNG NHẬP",
                Location = new Point(50, 300),
                Size = new Size(300, 45),
                BackColor = primaryColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnLogin.Click += (s, e) => {
                if (txtUser.Text == "admin" && txtPass.Text == "123")
                {
                    this.DialogResult = DialogResult.OK; 
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnExit = new Button
            {
                Text = "Thoát ứng dụng",
                Location = new Point(50, 355),
                Size = new Size(300, 30),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Gray,
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) => Application.Exit();

            this.Controls.AddRange(new Control[] { pnlTop, lblUser, txtUser, lblPass, txtPass, btnLogin, btnExit });
        }
    }
}