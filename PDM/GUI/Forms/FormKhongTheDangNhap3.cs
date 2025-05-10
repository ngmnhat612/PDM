using System;
using System.Windows.Forms;
using PDM.BLL;

namespace PDM
{
    public partial class FormKhongTheDangNhap3 : Form
    {
        public FormKhongTheDangNhap3()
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

        private void textBoxMatKhauMoi_Enter(object sender, EventArgs e)
        {
            if (textBoxMatKhauMoi.Text == "Mật khẩu mới")
            {
                textBoxMatKhauMoi.Text = "";
                textBoxMatKhauMoi.ForeColor = System.Drawing.Color.Black;
                textBoxMatKhauMoi.UseSystemPasswordChar = true;
            }
        }

        private void textBoxMatKhauMoi_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxMatKhauMoi.Text))
            {
                textBoxMatKhauMoi.Text = "Mật khẩu mới";
                textBoxMatKhauMoi.ForeColor = System.Drawing.Color.Gray;
                textBoxMatKhauMoi.UseSystemPasswordChar = false;
            }
        }

        private void textBoxNhapLaiMatKhauMoi_Enter(object sender, EventArgs e)
        {
            if (textBoxNhapLaiMatKhauMoi.Text == "Nhập lại mật khẩu mới")
            {
                textBoxNhapLaiMatKhauMoi.Text = "";
                textBoxNhapLaiMatKhauMoi.ForeColor = System.Drawing.Color.Black;
                textBoxNhapLaiMatKhauMoi.UseSystemPasswordChar = true;
            }
        }

        private void textBoxNhapLaiMatKhauMoi_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxNhapLaiMatKhauMoi.Text))
            {
                textBoxNhapLaiMatKhauMoi.Text = "Nhập lại mật khẩu mới";
                textBoxNhapLaiMatKhauMoi.ForeColor = System.Drawing.Color.Gray;
                textBoxNhapLaiMatKhauMoi.UseSystemPasswordChar = false;
            }
        }

        private void buttonGuiMa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxMatKhauMoi.Text) || textBoxMatKhauMoi.Text == "Mật khẩu mới")
            {
                labelThongBaoLoi.Text = "*Vui lòng nhập mật khẩu mới";
                return;
            }
            if (string.IsNullOrEmpty(textBoxNhapLaiMatKhauMoi.Text) || textBoxNhapLaiMatKhauMoi.Text == "Nhập lại mật khẩu mới")
            {
                labelThongBaoLoi.Text = "*Vui lòng nhập lại mật khẩu mới";
                return;
            }
            if (textBoxMatKhauMoi.Text != textBoxNhapLaiMatKhauMoi.Text)
            {
                labelThongBaoLoi.Text = "*Mật khẩu không khớp";
                return;
            }
            MessageBox.Show("Mật khẩu đã được thay đổi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Cập nhật mật khẩu mới vào cơ sở dữ liệu  
            string email = Properties.Settings.Default.TempEmail;
            string newPassword = textBoxMatKhauMoi.Text;
            var user = UpdatePasswordBLL.UpdatePassword(email, newPassword);
            if (user == null)
            {
                labelThongBaoLoi.Text = "*Có lỗi xảy ra khi cập nhật mật khẩu. Vui lòng thử lại.";
                return;
            }

            Properties.Settings.Default.TempEmail = "";
            Properties.Settings.Default.VCode = "";
            Properties.Settings.Default.Save();
            this.Dispose();
            FormDangNhap formDangNhap = new FormDangNhap();
            formDangNhap.ShowDialog();
        }
    }
}
