using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PDM.Session;

namespace PDM
{
    public partial class FormKhongTheDangNhap2 : Form
    {
        private ForgotPassword forgotPasswordInstance = new ForgotPassword();
        public FormKhongTheDangNhap2()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }



        private void buttonQuayLai_Click(object sender, EventArgs e)
        {
            this.Dispose();
            FormKhongTheDangNhap1 formKhongTheDangNhap1 = new FormKhongTheDangNhap1();
            formKhongTheDangNhap1.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            forgotPasswordInstance.SendVerificationCode(Properties.Settings.Default.TempEmail);
        }

        private void buttonGuiMa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxMaXacNhan.Text))
            {
                labelThongBaoLoi.Text = "*Vui lòng nhập mã xác nhận";
                return;
            }
            if (forgotPasswordInstance.IsCodeExpired())
            {
                labelThongBaoLoi.Text = "*Mã xác nhận đã hết hạn. Vui lòng gửi lại mã xác nhận";
                return;
            }
            if (textBoxMaXacNhan.Text.Trim() == Properties.Settings.Default.VCode)
            {
                labelThongBaoLoi.Text = "Mã xác nhận chính xác. Bạn có thể đặt lại mật khẩu.";
                this.Dispose();
                FormKhongTheDangNhap3 formDatLaiMatKhau = new FormKhongTheDangNhap3();
                formDatLaiMatKhau.ShowDialog();
            }
            else
            {
                labelThongBaoLoi.Text = "*Mã xác nhận không chính xác";
            }
        }

        private void textBoxMaXacNhan_Enter(object sender, EventArgs e)
        {
            if (textBoxMaXacNhan.Text == "Mã xác nhận")
            {
                textBoxMaXacNhan.Text = "";
                textBoxMaXacNhan.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void textBoxMaXacNhan_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxMaXacNhan.Text))
            {
                textBoxMaXacNhan.Text = "Mã xác nhận";
                textBoxMaXacNhan.ForeColor = System.Drawing.Color.Gray;
            }
        }
    }
}
