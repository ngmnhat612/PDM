using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PDM.GUI.UserControls
{
    public partial class BoLocTaiLieuControl : UserControl
    {
        // Khai báo thuộc tính chỉ đọc
        public string SelectedStatus => comboBoxTrangThai.SelectedItem?.ToString();
        public DateTime? CreatedDate => dateTimePickerNgayTao.Checked ? dateTimePickerNgayTao.Value.Date : (DateTime?)null;
        public DateTime? ReleaseDate => dateTimePickerNgayPhatHanh.Checked ? dateTimePickerNgayPhatHanh.Value.Date : (DateTime?)null;
        public DateTime? ExpiryDate => dateTimePickerNgayHetHan.Checked ? dateTimePickerNgayHetHan.Value.Date : (DateTime?)null;
        public string SelectedFormat => comboBoxDinhDang.SelectedItem?.ToString();
        public string SelectedRecordType => comboBoxDinhDang.SelectedItem?.ToString();

        public BoLocTaiLieuControl()
        {
            InitializeComponent();
        }

        private void BoLocTaiLieuControl_Load(object sender, EventArgs e)
        {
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

            comboBoxDinhDang.Items.AddRange(new string[]
            {
                ".pdf",
                ".doc",
                ".docx",
                ".xls",
                ".xlsx",
                ".ppt",
                ".pptx",
                ".dwg",
                ".dgn",
                ".jpg",
                ".png",
                ".tiff",
                ".txt",
                ".csv"
            });
            comboBoxDinhDang.SelectedIndex = -1;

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


    }
}
