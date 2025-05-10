using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PDM.BLL;
using PDM.Session;

namespace PDM
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // PANEL
        private void panelEmail_Click(object sender, EventArgs e)
        {
            textBoxEmail.Focus();
        }
        private void panelMatKhau_Click(object sender, EventArgs e)
        {
            textBoxMatKhau.Focus();
        }

        // BUTTON CLICK
        private void buttonDangNhap_Click(object sender, EventArgs e)
        {
            string email = textBoxEmail.Text.Trim();
            string matKhau = textBoxMatKhau.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matKhau))
            {
                labelThongBaoLoi.Text = "*Vui lòng nhập đầy đủ thông tin";
                return;
            }

            var user = UserBLL.GetUserByEmailAndPassword(email, matKhau);
            if (user != null)
            {
                // Lưu thông tin User vào CurrentUser
                CurrentUser.UserID = user.UserID;
                CurrentUser.UserEmail = user.UserEmail;
                CurrentUser.UserName = user.UserName;
                CurrentUser.UserTypeID = user.UserTypeID;
                CurrentUser.DepartmentID = user.DepartmentID;
                CurrentUser.PositionID = user.PositionID;

                // Tạo session
                SessionManager.TaoSession(user.UserID);

                // Mở MainForm
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                labelThongBaoLoi.Text = "*Email hoặc mật khẩu không đúng";
                textBoxEmail.Focus();
                textBoxMatKhau.Clear();
            }
        }

        private void linkLabelKhongTheDangNhap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            FormKhongTheDangNhap1 formKhongTheDangNhap = new FormKhongTheDangNhap1();
            formKhongTheDangNhap.ShowDialog();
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

        private void textBoxMatKhau_Enter(object sender, EventArgs e)
        {
            if (textBoxMatKhau.Text == "Mật khẩu")
            {
                textBoxMatKhau.Text = "";
                textBoxMatKhau.ForeColor = Color.Black;
                textBoxMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void textBoxMatKhau_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxMatKhau.Text))
            {
                textBoxMatKhau.Text = "Mật khẩu";
                textBoxMatKhau.ForeColor = Color.Gray;
                textBoxMatKhau.UseSystemPasswordChar = false;
            }
        }
    }
}
