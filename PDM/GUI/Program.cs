using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PDM
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            FormDangNhap formDangNhap = new FormDangNhap();
            if (formDangNhap.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm()); // Chỉ chạy MainForm nếu đăng nhập thành công
            }

            //Application.Run(new MainForm());
            //Application.Run(new FormThongTin());
            //Application.Run(new FormKhongTheDangNhap1());
            //Application.Run(new FormKhongTheDangNhap2());
            //Application.Run(new FormKhongTheDangNhap3());

        }
    }
}
