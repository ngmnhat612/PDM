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

namespace PDM
{
    public partial class DanhMucHoSoControl : UserControl
    {
        // Khai báo biến thành viên
        private List<Record> originalRecords = new List<Record>();

        public DanhMucHoSoControl()
        {
            InitializeComponent();
        }

        // CONTROLLOAD
        private void DanhMucHoSoControl_Load(object sender, EventArgs e)
        {
            LoadRecords();
        }

        private void toolStripButtonLamMoi_Click(object sender, EventArgs e)
        {
            LoadRecords();
        }

        // Phương thức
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

        public void LoadRecords()
        {
            originalRecords = RecordBLL.GetAllRecords();
            DisplayRecords(originalRecords);
        }

        private void DisplayRecords(List<Record> records)
        {
            dataGridViewDanhSachHoSo.Rows.Clear();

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

        public void SearchAndFilterRecords(
            string keyword,
            string recordType,
            string status,
            DateTime? createdDate,
            DateTime? releaseDate,
            DateTime? expiryDate)
        {
            keyword = keyword?.Trim().ToLower();

            var filtered = originalRecords.Where(r =>

                (string.IsNullOrEmpty(keyword) ||
                    (!string.IsNullOrEmpty(r.RecordCode) && r.RecordCode.ToLower().StartsWith(keyword)) ||
                    (!string.IsNullOrEmpty(r.RecordName) && r.RecordName.ToLower().StartsWith(keyword)) ||
                    (!string.IsNullOrEmpty(r.ProjectName) && r.ProjectName.ToLower().StartsWith(keyword)) ||
                    (!string.IsNullOrEmpty(r.AuthorName) && r.AuthorName.ToLower() == keyword)
                ) &&

                (string.IsNullOrEmpty(recordType) || r.RecordTypeName == recordType) &&
                (string.IsNullOrEmpty(status) || r.RecordStatus == status) &&

                (!createdDate.HasValue || r.RecordCreationDate.Date == createdDate.Value.Date) &&
                (!releaseDate.HasValue || (r.RecordReleaseDate.HasValue && r.RecordReleaseDate.Value.Date == releaseDate.Value.Date)) &&
                (!expiryDate.HasValue || (r.RecordExpiryDate.HasValue && r.RecordExpiryDate.Value.Date == expiryDate.Value.Date))
            ).ToList();

            DisplayRecords(filtered);
        }


    }
}
