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
using PDM.BLL;
using PDM.DAL;

namespace PDM
{
    public partial class DanhMucTaiLieuControl : UserControl
    {
        // Khai báo biến thành viên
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
            LoadDocumentsToDataGridView();
        }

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

        private void checkBoxBanVe_CheckedChanged(object sender, EventArgs e)
        {
            panelThongTinTaiLieu2.Visible = !panelThongTinTaiLieu2.Visible;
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
        private void LoadDocumentsToDataGridView()
        {
            dataGridViewDanhSachTaiLieu.Rows.Clear();
            var documents = DocumentBLL.GetAllDocuments();

            foreach (var d in documents)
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

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
