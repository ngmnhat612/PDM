using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PDM.DAL;

namespace PDM.GUI.UserControls
{
    public partial class BoLocHoSoControl : UserControl
    {
        // Khai báo thuộc tính chỉ đọc
        public string SelectedRecordType => comboBoxLoaiHoSo.SelectedItem?.ToString();
        public string SelectedStatus => comboBoxTrangThai.SelectedItem?.ToString();
        public DateTime? CreatedDate =>
            dateTimePickerNgayTao.Checked ? dateTimePickerNgayTao.Value.Date : (DateTime?)null;
        public DateTime? ReleaseDate =>
            dateTimePickerNgayPhatHanh.Checked ? dateTimePickerNgayPhatHanh.Value.Date : (DateTime?)null;
        public DateTime? ExpiryDate =>
            dateTimePickerNgayHetHan.Checked ? dateTimePickerNgayHetHan.Value.Date : (DateTime?)null;

        public BoLocHoSoControl()
        {
            InitializeComponent();
        }

        private void BoLocHoSoControl_Load(object sender, EventArgs e)
        {
            LoadRecordTypeNamesToComboBox();
            comboBoxTrangThai.Items.AddRange(new string[]
            {
                "Khởi tạo",
                "Chờ phê duyệt",
                "Chờ bổ sung",
                "Từ chối",
                "Đang lưu hành",
                "Lưu trữ",
                "Hết hiệu lực",
                "Đã hủy"
            });
            comboBoxTrangThai.SelectedIndex = -1;

        }

        private void dateTimePickerNgayTao_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePickerNgayTao.Checked)
            {
                dateTimePickerNgayPhatHanh.Checked = false;
                dateTimePickerNgayHetHan.Checked = false;
            }
        }
        private void dateTimePickerNgayPhatHanh_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePickerNgayPhatHanh.Checked)
            {
                dateTimePickerNgayTao.Checked = false;
                dateTimePickerNgayHetHan.Checked = false;
            }
        }
        private void dateTimePickerNgayHetHan_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePickerNgayHetHan.Checked)
            {
                dateTimePickerNgayTao.Checked = false;
                dateTimePickerNgayPhatHanh.Checked = false;
            }
        }

        // Phương thức
        private void LoadRecordTypeNamesToComboBox()
        {
            var recordTypeNameList = RecordTypeDAL.GetAllRecordTypeNames();
            comboBoxLoaiHoSo.Items.Clear();
            comboBoxLoaiHoSo.Items.AddRange(recordTypeNameList.ToArray());
            comboBoxLoaiHoSo.SelectedIndex = -1;
        }

    }
}
