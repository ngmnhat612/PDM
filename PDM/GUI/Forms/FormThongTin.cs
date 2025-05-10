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
using PDM.DTO;
using PDM.Session;

namespace PDM
{
    public partial class FormThongTin : Form
    {
        public FormThongTin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            buttonXacNhanThongTin.Enabled = false;
        }

        private void FormThongTin_Load(object sender, EventArgs e)
        {
            LoadDataToFormThongTin();
        }

        private void buttonThayDoiMatKhau_Click(object sender, EventArgs e)
        {
            FormThayDoiMatKhau formThayDoiMatKhau = new FormThayDoiMatKhau();
            formThayDoiMatKhau.ShowDialog();
        }

        private void buttonCapNhatThongTinCaNhan_Click(object sender, EventArgs e)
        {
            // admin
            if (CurrentUser.UserID == 1)
            {
                MessageBox.Show("Bạn không có quyền thay đổi thông tin cá nhân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            textBoxHoTen.ReadOnly = false;
            buttonCapNhatThongTinCaNhan.Enabled = false;
            buttonXacNhanThongTin.Enabled = true;
        }

        private void buttonXacNhanThongTin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (UserBLL.UpdateUserName(CurrentUser.UserID, textBoxHoTen.Text))
                {
                    MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataToFormThongTin();
                }
                else
                {
                    MessageBox.Show("Cập nhật thông tin thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                textBoxHoTen.ReadOnly = true;
                buttonCapNhatThongTinCaNhan.Enabled = true;
                buttonXacNhanThongTin.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức
        private void LoadDataToFormThongTin()
        {
            UserProfile profile = UserBLL.GetUserProfile(CurrentUser.UserID);
            textBoxHoTen.Text = profile.UserName;
            textBoxEmail.Text = profile.UserEmail;
            textBoxPhongBan.Text = profile.DepartmentName;
            textBoxChucVu.Text = profile.PositionName;
            textBoxQuyenHeThong.Text = profile.PermissionName;
            textBoxLoaiNguoiDung.Text = profile.UserTypeName;

        }

    }
}
