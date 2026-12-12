using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Khởi tạo cấu hình ứng dụng và mở FormLogin trước để đăng nhập
            ApplicationConfiguration.Initialize();
            Application.Run(new FormLogin());
        }
    }
}
