using System;
using System.Windows.Forms;

namespace quanly
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // BƯỚC 1: Tạo một bản sao của trang Login
            LoginForm fLogin = new LoginForm();

            // BƯỚC 2: Hiện trang Login lên trước (dùng ShowDialog)
            // Nếu người dùng nhập đúng (admin/123) và nhấn nút Đăng nhập
            if (fLogin.ShowDialog() == DialogResult.OK)
            {
                // BƯỚC 3: Nếu đăng nhập đúng mới cho vào trang chính
                Application.Run(new Form1());
            }
            else
            {
                // Nếu nhấn thoát hoặc nhập sai thì đóng hẳn ứng dụng
                Application.Exit();
            }
        }
    }
}