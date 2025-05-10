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

        }

        private void buttonXacNhanThongTin_Click(object sender, EventArgs e)
        {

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
