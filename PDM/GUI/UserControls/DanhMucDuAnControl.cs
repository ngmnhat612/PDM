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
    public partial class DanhMucDuAnControl : UserControl
    {
        public DanhMucDuAnControl()
        {
            InitializeComponent();
        }
        // CONTROLLOAD
        private void DanhMucDuAnControl_Load(object sender, EventArgs e)
        {
            LoadProjectsToDataGridView();
        }

        public void SelectTabPageByName(string tabName)
        {
            foreach (TabPage tab in tabControlDanhMucDuAn.TabPages)
            {
                if (tab.Name == tabName)
                {
                    tabControlDanhMucDuAn.SelectedTab = tab;
                    break;
                }
            }
        }

        // Phương thức
        private void LoadProjectsToDataGridView()
        {
            dataGridViewDanhSachDuAn.Rows.Clear();
            var projects = ProjectBLL.GetAllProjects();

            foreach (var p in projects)
            {
                dataGridViewDanhSachDuAn.Rows.Add(
                    p.ProjectCode,
                    p.ProjectName,
                    p.ManagerName,
                    p.ProjectStatus,
                    p.ProjectCreationDate.ToString("dd/MM/yyyy"),
                    p.ProjectStartDate?.ToString("dd/MM/yyyy"),
                    p.ProjectEndDate?.ToString("dd/MM/yyyy"),
                    p.ProjectDescription,
                    p.ProjectNote
                );
            }
        }

        private void buttonThemDuAn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxMaDuAn.Text) || textBoxMaDuAn.Text.Trim() == "Mã dự án")
            {
                MessageBox.Show("Vui lòng nhập mã dự án", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(textBoxTenDuAn.Text) || textBoxTenDuAn.Text.Trim() == "Tên dự án")
            {
                MessageBox.Show("Vui lòng nhập tên dự án", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(comboBoxTrangThaiDuAn.Text) || comboBoxTrangThaiDuAn.Text.Trim() == "Trạng thái dự án")
            {
                MessageBox.Show("Vui lòng chọn trạng thái dự án", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Thêm dự án mới
            bool result = ProjectBLL.AddProject(
                CurrentUser.UserID,
                textBoxMaDuAn.Text,
                textBoxTenDuAn.Text,
                comboBoxTrangThaiDuAn.Text,
                DateTime.Now,
                dateTimePickerNgayBatDauDuAn.Value,
                dateTimePickerNgayKetThucDuAn.Value,
                textBoxMoTaDuAn.Text,
                textBoxGhiChu.Text
            );
            if (result)
            {
                MessageBox.Show("Thêm dự án thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProjectsToDataGridView();
            }
            else
            {
                MessageBox.Show("Thêm dự án thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
