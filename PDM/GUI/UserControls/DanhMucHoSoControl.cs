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

    }
}
