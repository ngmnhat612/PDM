using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using PDM.BLL;
using PDM.DTO;

namespace PDM
{
    public partial class FormKhongTheDangNhap : Form
    {
        public FormKhongTheDangNhap()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // PANEL CLICK
        private void panelEmail_Click(object sender, EventArgs e)
        {
            textBoxEmail.Focus();
        }

        // BUTTON CLICK
        private void buttonGuiMa_Click(object sender, EventArgs e)
        {
            string email = textBoxEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                labelThongBaoLoi.Text = "*Vui lòng nhập email";
                return;
            }
            if (!Regex.IsMatch(textBoxEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                labelThongBaoLoi.Text = "*Địa chỉ Email không hợp lệ";
                return;
            }

            if (UserBLL.IsEmailExists(email))
            {
                string maXacNhan = EmailService.GenerateVerificationCode();

                FormKhongTheDangNhap1 f = new FormKhongTheDangNhap1(email, maXacNhan);
                f.ShowDialog();
            }
            else
            {
                labelThongBaoLoi.Text = "*Địa chỉ email không hợp lệ";
            }
        }

        private void buttonQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
