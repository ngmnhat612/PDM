using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PDM.BLL;
using PDM.DTO;

namespace PDM
{
    public partial class QuanLyNguoiDungControl : UserControl
    {
        private readonly UserBLL userBLL;

        public QuanLyNguoiDungControl()
        {
            InitializeComponent();
            userBLL = new UserBLL();
            LoadUserList();
        }

        private void LoadUserList()
        {
            try
            {
                List<UserDTO> users = userBLL.GetAllUsers();

                if (users == null || users.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu người dùng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridViewDanhSachNguoiDung.Rows.Clear();
                    return;
                }

                dataGridViewDanhSachNguoiDung.Rows.Clear();

                foreach (var user in users)
                {
                    dataGridViewDanhSachNguoiDung.Rows.Add(
                        user.UserName,
                        user.UserEmail,
                        user.UserTypeName,
                        user.DepartmentName,
                        user.PositionName,
                        user.UserStatus,
                        user.ExpiryDate?.ToString("dd/MM/yyyy"),
                        user.UserTypeCode
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách người dùng.\nLỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dataGridViewDanhSachNguoiDung_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
