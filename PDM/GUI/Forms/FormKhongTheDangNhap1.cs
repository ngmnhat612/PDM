using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using PDM.Session;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Util.Store;
using static Google.Apis.Gmail.v1.GmailService;
using System.IO;
using System.Threading;
using Google.Apis.Gmail.v1;
using Google.Apis.Services;
using PDM.DAL;
using PDM.BLL;

namespace PDM
{
    public partial class FormKhongTheDangNhap1 : Form
    {
        private ForgotPassword forgotPasswordInstance = new ForgotPassword();

        public FormKhongTheDangNhap1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void buttonGuiMa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxEmail.Text) || textBoxEmail.Text.Trim() == "Email")
            {
                labelThongBaoLoi.Text = "*Vui lòng nhập địa chỉ email";
                return;
            }
            if (!Regex.IsMatch(textBoxEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                labelThongBaoLoi.Text = "*Địa chỉ email không hợp lệ";
                return;
            }
            // Kiểm tra xem email có tồn tại trong hệ thống hay không  
            var user = UserCheckBLL.CheckEmail(textBoxEmail.Text.Trim());
            if (user == null)  
            {
                labelThongBaoLoi.Text = "*Địa chỉ email không tồn tại trong hệ thống";
                return;
            }

            try
            {
                forgotPasswordInstance.SendVerificationCode(textBoxEmail.Text.Trim());
                labelThongBaoLoi.Text = "Mã xác nhận đã được gửi đến địa chỉ email của bạn.";
                Properties.Settings.Default.TempEmail = textBoxEmail.Text.Trim();
                Properties.Settings.Default.Save();
                this.Dispose();
                FormKhongTheDangNhap2 formKhongTheDangNhap2 = new FormKhongTheDangNhap2();
                formKhongTheDangNhap2.ShowDialog();
            }
            catch (ArgumentException ex)
            {
                labelThongBaoLoi.Text = "*Địa chỉ email không hợp lệ";
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (Exception ex)
            {
                labelThongBaoLoi.Text = "*Có lỗi xảy ra khi gửi mã xác nhận. Vui lòng thử lại.";
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
        }

        private void textBoxEmail_Enter(object sender, EventArgs e)
        {
            if (textBoxEmail.Text == "Email")
            {
                textBoxEmail.Text = "";
                textBoxEmail.ForeColor = Color.Black;
            }
        }

        private void textBoxEmail_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxEmail.Text))
            {
                textBoxEmail.Text = "Email";
                textBoxEmail.ForeColor = Color.Gray;
            }
        }

        private void buttonQuayLai_Click(object sender, EventArgs e)
        {
            this.Dispose();
            FormDangNhap formDangNhap = new FormDangNhap();
            formDangNhap.ShowDialog();
        }
    }

}
