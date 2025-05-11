using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PDM.GUI.UserControls
{
    public partial class BoLocDuAnControl : UserControl
    {
        // Khai báo thuộc tính chỉ đọc
        public string SelectedStatus => comboBoxTrangThai.SelectedItem?.ToString();
        public DateTime? CreatedDate => dateTimePickerNgayTao.Checked ? dateTimePickerNgayTao.Value.Date : (DateTime?)null;
        public DateTime? StartDate => dateTimePickerNgayBatDau.Checked ? dateTimePickerNgayBatDau.Value.Date : (DateTime?)null;
        public DateTime? EndDate => dateTimePickerNgayKetThuc.Checked ? dateTimePickerNgayKetThuc.Value.Date : (DateTime?)null;


        public BoLocDuAnControl()
        {
            InitializeComponent();
        }

        private void BoLocDuAnControl_Load(object sender, EventArgs e)
        {
            comboBoxTrangThai.Items.AddRange(new string[]
            {
                "Chưa khởi động",
                "Đang thực hiện",
                "Tạm dừng",
                "Hoàn thành",
                "Đã hủy"
            });
            comboBoxTrangThai.SelectedIndex = -1;
        }

        private void dateTimePickerNgayTao_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePickerNgayTao.Checked)
            {
                dateTimePickerNgayBatDau.Checked = false;
                dateTimePickerNgayKetThuc.Checked = false;
            }
        }
        private void dateTimePickerNgayBatDau_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePickerNgayBatDau.Checked)
            {
                dateTimePickerNgayTao.Checked = false;
                dateTimePickerNgayKetThuc.Checked = false;
            }
        }
        private void dateTimePickerNgayKetThuc_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePickerNgayKetThuc.Checked)
            {
                dateTimePickerNgayTao.Checked = false;
                dateTimePickerNgayBatDau.Checked = false;
            }
        }

    }
}
