using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using PDM.BLL;
using PDM.DAL;
using PDM.DTO;

namespace PDM
{
    public partial class DanhMucTaiLieuControl : UserControl
    {
        // Khai báo biến thành viên
        private List<Document> originalDocuments = new List<Document>();

        private string uploadedFilePath = "";
        private string uploadedFileName = "";
        private string uploadedFileExtension = "";
        private int uploadedFileSize = 0;

        public DanhMucTaiLieuControl()
        {
            InitializeComponent();
        }

        // CONTROLLOAD
        private void DanhMucTaiLieuControl_Load(object sender, EventArgs e)
        {
            LoadDocuments();
        }

        //
        private void checkBoxBanVe_CheckedChanged(object sender, EventArgs e)
        {
            panelThongTinTaiLieu2.Visible = !panelThongTinTaiLieu2.Visible;
        }

        //
        private void toolStripButtonLamMoi_Click(object sender, EventArgs e)
        {
            LoadDocuments();
        }

        // BUTTONCLICK
        private void buttonDinhKem_Click(object sender, EventArgs e)
        {
            flowLayoutPanelDinhKem.Visible = !flowLayoutPanelDinhKem.Visible;
        }
        private void btnThietBi_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Chọn file";
            dialog.Filter = "All files (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = dialog.FileName;
                uploadedFileName = Path.GetFileName(selectedPath);
                uploadedFileExtension = Path.GetExtension(uploadedFileName);
                uploadedFileSize = (int)new FileInfo(selectedPath).Length;

                // Copy file vào thư mục cấu hình
                string uploadFolder = ConfigurationManager.AppSettings["UploadFolder"];
                Directory.CreateDirectory(uploadFolder);
                uploadedFilePath = Path.Combine(uploadFolder, uploadedFileName);
                File.Copy(selectedPath, uploadedFilePath, true);

                // Thể hiện đã tải xong
                MessageBox.Show("Đã tải lên: " + uploadedFileName, "Tải lên thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                labelDaDinhKem.Text = "Đã đính kèm: " + uploadedFileName;
            }
        }
        private void buttonThemTaiLieu_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrEmpty(uploadedFilePath))
            //{
            //    MessageBox.Show("Vui lòng tải tệp lên trước khi thêm tài liệu.", "Thiếu tệp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //// Lấy thông tin từ các TextBox, ComboBox, DateTimePicker...
            //string maTaiLieu = txtMaTaiLieu.Text;
            //string tenTaiLieu = txtTenTaiLieu.Text;
            //int loaiTaiLieu = Convert.ToInt32(cboLoaiTaiLieu.SelectedValue);
            //string trangThai = cboTrangThai.Text;
            //string nguonGoc = cboNguonGoc.Text;

            //// Các trường ngày, số hiệu, mô tả...
            //string moTa = txtMoTa.Text;
            //DateTime? ngayPhatHanh = dtpNgayPhatHanh.Value;
            //DateTime? ngayHetHan = dtpNgayHetHan.Value;

            //// → Gọi hàm thêm vào database
            //DocumentDTO doc = new DocumentDTO
            //{
            //    DocumentCode = maTaiLieu,
            //    DocumentName = tenTaiLieu,
            //    DocumentTypeID = loaiTaiLieu,
            //    DocumentStatus = trangThai,
            //    DocumentOrigin = nguonGoc,
            //    DocumentDescription = moTa,
            //    DocumentReleaseDate = ngayPhatHanh,
            //    DocumentExpiryDate = ngayHetHan,
            //    DocumentFilePath = uploadedFilePath,
            //    DocumentFileExtension = uploadedFileExtension,
            //    DocumentSize = uploadedFileSize,
            //    UserID = SessionInfo.CurrentUser.UserID, // hoặc user giả định
            //    DocumentUploadDate = DateTime.Now
            //};

            //bool result = documentBLL.AddDocument(doc);
            //if (result)
            //{
            //    MessageBox.Show("Đã thêm tài liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //else
            //{
            //    MessageBox.Show("Thêm tài liệu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }


        // OPENFILEDIALOG
        private void openFileDialog_FileOk(object sender, CancelEventArgs e)
        {

        }

        // Phương thức
        public void SelectTabPageByName(string tabName)
        {
            foreach (TabPage tab in tabControlDanhMucTaiLieu.TabPages)
            {
                if (tab.Name == tabName)
                {
                    tabControlDanhMucTaiLieu.SelectedTab = tab;
                    break;
                }
            }
        }

        public void LoadDocuments()
        {
            originalDocuments = DocumentBLL.GetAllDocuments();
            DisplayDocuments(originalDocuments);
        }

        private void DisplayDocuments(List<Document> docs)
        {
            dataGridViewDanhSachTaiLieu.Rows.Clear();

            foreach (var d in docs)
            {
                dataGridViewDanhSachTaiLieu.Rows.Add(
                    d.DocumentCode,
                    d.DocumentName,
                    d.RecordNames,
                    d.UploaderName,
                    d.DocumentStatus,
                    d.DocumentUploadDate.ToString("dd/MM/yyyy"),
                    d.DocumentReleaseDate?.ToString("dd/MM/yyyy"),
                    d.DocumentExpiryDate?.ToString("dd/MM/yyyy"),
                    d.DocumentRevision,
                    d.DocumentFileExtension,
                    d.DocumentDescription,
                    d.DocumentNote
                );
            }
        }

        public void SearchAndFilterDocuments(
            string keyword,
            string status,
            string format,
            DateTime? uploadDate,
            DateTime? releaseDate,
            DateTime? expiryDate)
        {
            keyword = keyword?.Trim().ToLower();

            var filtered = originalDocuments.Where(d =>

                (string.IsNullOrEmpty(keyword) ||
                    (!string.IsNullOrEmpty(d.DocumentCode) && d.DocumentCode.ToLower().StartsWith(keyword)) ||
                    (!string.IsNullOrEmpty(d.DocumentName) && d.DocumentName.ToLower().StartsWith(keyword)) ||
                    (!string.IsNullOrEmpty(d.RecordNames) && d.RecordNames.ToLower().Contains(keyword))     ||
                    (!string.IsNullOrEmpty(d.UploaderName) && d.UploaderName.ToLower() == keyword)
                ) &&

                (string.IsNullOrEmpty(status) || d.DocumentStatus == status) &&
                (string.IsNullOrEmpty(format) || d.DocumentFileExtension == format) &&

                (!uploadDate.HasValue || d.DocumentUploadDate.Date == uploadDate.Value.Date) &&
                (!releaseDate.HasValue || (d.DocumentReleaseDate.HasValue && d.DocumentReleaseDate.Value.Date == releaseDate.Value.Date)) &&
                (!expiryDate.HasValue || (d.DocumentExpiryDate.HasValue && d.DocumentExpiryDate.Value.Date == expiryDate.Value.Date))
            ).ToList();

            DisplayDocuments(filtered);
        }


    }
}
