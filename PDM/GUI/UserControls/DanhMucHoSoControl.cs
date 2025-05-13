using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Mapping;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PDM.BLL;
using PDM.Session;

namespace PDM
{
    public partial class DanhMucHoSoControl : UserControl
    {
        public DanhMucHoSoControl()
        {
            InitializeComponent();
        }

        // CONTROLLOAD
        private void DanhMucHoSoControl_Load(object sender, EventArgs e)
        {
            LoadRecordsToDataGridView();
            dataGridViewDanhSachHoSo.Columns["ColumnSoPhienBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        public void SelectTabPageByName(string tabName)
        {
            foreach (TabPage tab in tabControlDanhMucHoSo.TabPages)
            {
                if (tab.Name == tabName)
                {
                    tabControlDanhMucHoSo.SelectedTab = tab;
                    break;
                }
            }
        }

        // Phương thức
        private void LoadRecordsToDataGridView()
        {
            dataGridViewDanhSachHoSo.Rows.Clear();
            var records = RecordBLL.GetAllRecords();

            foreach (var r in records)
            {
                dataGridViewDanhSachHoSo.Rows.Add(
                    r.RecordCode,
                    r.RecordName,
                    r.RecordTypeName,
                    r.ProjectName,
                    r.AuthorName,
                    r.RecordStatus,
                    r.RecordCreationDate.ToString("dd/MM/yyyy"),
                    r.RecordReleaseDate?.ToString("dd/MM/yyyy"),
                    r.RecordExpiryDate?.ToString("dd/MM/yyyy"),
                    r.RecordVersion,
                    r.RecordDescription,
                    r.RecordNote
                );
            }
        }

        private void buttonThemHoSo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxMaHoSo.Text) || textBoxMaHoSo.Text.Trim() == "Mã hồ sơ")
            {
                MessageBox.Show("Vui lòng nhập mã hồ sơ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(textBoxTenHoSo.Text) || textBoxTenHoSo.Text.Trim() == "Tên hồ sơ")
            {
                MessageBox.Show("Vui lòng nhập tên hồ sơ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(comboBoxLoaiHoSo.Text) || comboBoxLoaiHoSo.Text.Trim() == "Mã loại hồ sơ")
            {
                MessageBox.Show("Vui lòng nhập mã loại hồ sơ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (int.TryParse(comboBoxLoaiHoSo.Text, out int recordTypeID) == false)
            {
                MessageBox.Show("Mã loại hồ sơ không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(textBoxThuocVeDuAn.Text) || textBoxThuocVeDuAn.Text.Trim() == "Mã dự án")
            {
                MessageBox.Show("Vui lòng nhập mã dự án!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (int.TryParse(textBoxThuocVeDuAn.Text, out int projectID) == false)
            {
                MessageBox.Show("Mã dự án không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(comboBoxTrangThaiHoSo.Text) || comboBoxTrangThaiHoSo.Text.Trim() == "Trạng thái hồ sơ")
            {
                MessageBox.Show("Vui lòng nhập trạng thái hồ sơ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Fix: Replace `textBoxThuocVeDuAn.Value` with `projectID`  
            bool result = RecordBLL.AddRecord(
                CurrentUser.UserID,
                textBoxMaHoSo.Text,
                textBoxTenHoSo.Text,
                //comboBoxLoaiHoSo,
                recordTypeID,
                projectID,
                comboBoxTrangThaiHoSo.Text,
                DateTime.Now,
                dateTimePickerNgayPhatHanhHoSo.Value,
                dateTimePickerNgayHetHanHoSo.Value,
                int.Parse(textBoxSoPhienBan.Text),
                textBoxMoTaHoSo.Text,
                textBoxGhiChu.Text
            );
            if (result)
            {
                MessageBox.Show("Thêm hồ sơ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRecordsToDataGridView();
            }
            else
            {
                MessageBox.Show("Thêm hồ sơ thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
