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
using PDM.GUI.UserControls;
using PDM.Session;

namespace PDM
{
    public partial class MainForm : Form
    {
        // Khai báo biến thành viên
        private bool daLoadThongBao = false;
        private bool daDangXuat = false;

        private DanhMucDuAnControl danhMucDuAn;
        private DanhMucHoSoControl danhMucHoSo;
        private DanhMucTaiLieuControl danhMucTaiLieu;
        private BoLocDuAnControl boLocDuAn;
        private BoLocHoSoControl boLocHoSo;
        private BoLocTaiLieuControl boLocTaiLieu;
        private PheDuyetControl pheDuyet;
        private ThietLapQuyTrinhPheDuyetControl thietLapQuyTrinhPheDuyet;
        private ThietLapMaControl thietLapMa;
        private QuanLyNguoiDungControl quanLyNguoiDung;

        public MainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // FORMLOAD & FORMCLOSING
        private void MainForm_Load(object sender, EventArgs e)
        {
            NotificationBLL.CheckAndSendExpiryWarnings();

        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!daDangXuat)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn thật sự muốn thoát?",
                    "Thông Báo",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
            }

            SessionManager.EndSession();
        }

        // PICTURECLICK
        private void picturePDM_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in panelMain.Controls.OfType<UserControl>().ToList())
                panelMain.Controls.Remove(ctrl);
            panelMain.Controls.Add(labelVer);
        }
        private void pictureNguoiDung_Click(object sender, EventArgs e)
        {
            flowLayoutPanelNguoiDung.Visible = !flowLayoutPanelNguoiDung.Visible;
            panelThongBao.Visible = false;
            panelBoLoc.Visible = false;
            panelEmail.Visible = false;
        }
        private void pictureThongBao_Click(object sender, EventArgs e)
        {
            panelThongBao.Visible = !panelThongBao.Visible;
            flowLayoutPanelNguoiDung.Visible = false;
            panelBoLoc.Visible = false;
            panelEmail.Visible = false;

            if (!daLoadThongBao)
            {
                LoadNotificationsToDataGridView();
                daLoadThongBao = true;
            }
        }
        private void pictureEmail_Click(object sender, EventArgs e)
        {
            panelEmail.Visible = !panelEmail.Visible;
            flowLayoutPanelNguoiDung.Visible = false;
            panelBoLoc.Visible = false;
            panelThongBao.Visible = false;
        }
        private void buttonMoi_Click(object sender, EventArgs e)
        {
            flowLayoutPanelMoi.Visible = !flowLayoutPanelMoi.Visible;
        }

        // Chức năng Tìm kiếm và Lọc
        private void pictureTimKiem_Click(object sender, EventArgs e)
        {
            panelBoLoc.Visible = false;

            string keyword = textBoxSearch.Text.Trim();

            if (panelMain.Controls.Contains(danhMucDuAn))
            {
                if (boLocDuAn != null)
                {
                    string status = boLocDuAn.SelectedStatus;
                    DateTime? createdDate = boLocDuAn.CreatedDate;
                    DateTime? startDate = boLocDuAn.StartDate;
                    DateTime? endDate = boLocDuAn.EndDate;

                    danhMucDuAn.SearchAndFilterProjects(keyword, status, createdDate, startDate, endDate);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy bộ lọc dự án.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (panelMain.Controls.Contains(danhMucHoSo))
            {
                if (boLocHoSo != null)
                {
                    string recordType = boLocHoSo.SelectedRecordType;
                    string status = boLocHoSo.SelectedStatus;
                    DateTime? createdDate = boLocHoSo.CreatedDate;
                    DateTime? releaseDate = boLocHoSo.ReleaseDate;
                    DateTime? expiryDate = boLocHoSo.ExpiryDate;

                    danhMucHoSo.SearchAndFilterRecords(keyword, recordType, status, createdDate, releaseDate, expiryDate);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy bộ lọc hồ sơ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (panelMain.Controls.Contains(danhMucTaiLieu))
            {
                if (boLocTaiLieu != null)
                {
                    string status = boLocTaiLieu.SelectedStatus;
                    string format = boLocTaiLieu.SelectedFormat;
                    DateTime? uploadDate = boLocTaiLieu.CreatedDate;
                    DateTime? releaseDate = boLocTaiLieu.ReleaseDate;
                    DateTime? expiryDate = boLocTaiLieu.ExpiryDate;

                    danhMucTaiLieu.SearchAndFilterDocuments(keyword, status, format, uploadDate, releaseDate, expiryDate);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy bộ lọc tài liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show(
                    "Bạn cần mở mục 'Danh mục' trước khi tìm kiếm.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
        private void pictureBoLoc_Click(object sender, EventArgs e)
        {
            panelBoLoc.Visible = !panelBoLoc.Visible;
            panelThongBao.Visible = false;
            flowLayoutPanelNguoiDung.Visible = false;
            panelEmail.Visible = false;
        }
        private void buttonDanhMucDuAn_Click(object sender, EventArgs e)
        {
            RemoveCurrentUserControlFromPanel();

            if (danhMucDuAn == null)
                danhMucDuAn = new DanhMucDuAnControl();
            panelMain.Controls.Add(danhMucDuAn);
            danhMucDuAn.SelectTabPageByName("tabPageDanhSachDuAn");

            panelBoLoc.BringToFront();
            panelThongBao.BringToFront();
            panelEmail.BringToFront();
            flowLayoutPanelNguoiDung.BringToFront();

            panelBoLoc1.Controls.Clear();
            if (boLocDuAn == null)
                boLocDuAn = new BoLocDuAnControl();
            panelBoLoc1.Controls.Add(boLocDuAn);
        }

        private void buttonDanhMucHoSo_Click(object sender, EventArgs e)
        {
            RemoveCurrentUserControlFromPanel();

            if (danhMucHoSo == null)
                danhMucHoSo = new DanhMucHoSoControl();
            panelMain.Controls.Add(danhMucHoSo);
            danhMucHoSo.SelectTabPageByName("tabPageDanhSachHoSo");

            panelBoLoc.BringToFront();
            panelThongBao.BringToFront();
            panelEmail.BringToFront();
            flowLayoutPanelNguoiDung.BringToFront();

            panelBoLoc1.Controls.Clear();
            if (boLocHoSo == null)
                boLocHoSo = new BoLocHoSoControl();
            panelBoLoc1.Controls.Add(boLocHoSo);
        }
        private void buttonDanhMucTaiLieu_Click(object sender, EventArgs e)
        {
            RemoveCurrentUserControlFromPanel();

            if (danhMucTaiLieu == null)
                danhMucTaiLieu = new DanhMucTaiLieuControl();
            panelMain.Controls.Add(danhMucTaiLieu);
            danhMucTaiLieu.SelectTabPageByName("tabPageDanhSachTaiLieu");

            panelBoLoc.BringToFront();
            panelThongBao.BringToFront();
            panelEmail.BringToFront();
            flowLayoutPanelNguoiDung.BringToFront();

            panelBoLoc1.Controls.Clear();
            if (boLocTaiLieu == null)
                boLocTaiLieu = new BoLocTaiLieuControl();
            panelBoLoc1.Controls.Add(boLocTaiLieu);
        }

        //
        private void buttonPheDuyet_Click(object sender, EventArgs e)
        {
            RemoveCurrentUserControlFromPanel();

            // Tạo một instance của UserControl
            PheDuyetControl pheDuyet = new PheDuyetControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(pheDuyet);
        }
        private void buttonTLQTPD_Click(object sender, EventArgs e)
        {
            RemoveCurrentUserControlFromPanel();

            // Tạo một instance của UserControl
            ThietLapQuyTrinhPheDuyetControl thietLapQuyTrinhPheDuyet = new ThietLapQuyTrinhPheDuyetControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(thietLapQuyTrinhPheDuyet);
        }
        private void buttonThietLapMa_Click(object sender, EventArgs e)
        {
            RemoveCurrentUserControlFromPanel();

            // Tạo một instance của UserControl
            ThietLapMaControl thietLapMa = new ThietLapMaControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(thietLapMa);
        }
        private void buttonQuanLyNguoiDung_Click(object sender, EventArgs e)
        {
            RemoveCurrentUserControlFromPanel();

            // Tạo một instance của UserControl
            QuanLyNguoiDungControl quanLyNguoiDung = new QuanLyNguoiDungControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(quanLyNguoiDung);
        }
        private void buttonHoSo_Click(object sender, EventArgs e)
        {
            FormThongTin formThongTin = new FormThongTin();
            formThongTin.ShowDialog();
        }
        private void buttonDangXuat_Click(object sender, EventArgs e)
        {
            daDangXuat = true;

            // Kết thúc session
            SessionManager.EndSession();
            CurrentUser.Clear();

            this.Hide();

            FormDangNhap formDangNhap = new FormDangNhap();
            daLoadThongBao = false;

            if (formDangNhap.ShowDialog() == DialogResult.OK)
            {
                daDangXuat = false; // Reset lại
                this.Show();
            }
            else
            {
                this.Close(); // Đây sẽ gọi FormClosing, ta kiểm tra isDangXuat bên dưới
            }
        }
        private void buttonDuAnMoi_Click(object sender, EventArgs e)
        {
            // Xóa các control cũ trong panelMain
            panelMain.Controls.Clear();
            // Tạo một instance của UserControl
            DanhMucDuAnControl danhMucDuAn = new DanhMucDuAnControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(danhMucDuAn);
            // Gọi method SelectTabPageByName và truyền tên tabPage cần chọn
            danhMucDuAn.SelectTabPageByName("tabPageNhapLieuDuAn");
        }
        private void buttonHoSoMoi_Click(object sender, EventArgs e)
        {
            // Xóa các control cũ trong panelMain
            panelMain.Controls.Clear();
            // Tạo một instance của UserControl
            DanhMucHoSoControl danhMucHoSo = new DanhMucHoSoControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(danhMucHoSo);
            // Gọi method SelectTabPageByName và truyền tên tabPage cần chọn
            danhMucHoSo.SelectTabPageByName("tabPageNhapLieuHoSo");
        }
        private void buttonTaiLieuMoi_Click(object sender, EventArgs e)
        {
            // Xóa các control cũ trong panelMain
            panelMain.Controls.Clear();
            // Tạo một instance của UserControl
            DanhMucTaiLieuControl danhMucTaiLieu = new DanhMucTaiLieuControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(danhMucTaiLieu);
            // Gọi method SelectTabPageByName và truyền tên tabPage cần chọn
            danhMucTaiLieu.SelectTabPageByName("tabPageNhapLieuTaiLieu");
        }

        // DATAGRIDVIEW EVENT
        private void dataGridViewThongBaoChuaDoc_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Đảm bảo dòng và cột nằm trong phạm vi hợp lệ
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Kiểm tra nếu cột “Đã đọc” bị thay đổi
            if (e.ColumnIndex == dataGridViewThongBaoChuaDoc.Columns["ColumnDaDoc"].Index)
            {
                var row = dataGridViewThongBaoChuaDoc.Rows[e.RowIndex];

                bool isChecked = Convert.ToBoolean(row.Cells["ColumnDaDoc"].Value);
                if (isChecked)
                {
                    int notificationID = Convert.ToInt32(row.Cells["ColumnNotificationID"].Value);
                    int userID = CurrentUser.UserID;

                    NotificationBLL.MarkNotificationAsRead(notificationID, userID);
                }
            }
        }
        private void dataGridViewThongBaoChuaDoc_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridViewThongBaoChuaDoc.IsCurrentCellDirty)
            {
                dataGridViewThongBaoChuaDoc.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        // DATETIMEPICKERVALUECHANGED
        private void dateTimePickerNgayTao_ValueChanged(object sender, EventArgs e)
        {
            //if (dateTimePickerNgayTao.Checked)
            //{
            //    dateTimePickerNgayBatDau.Checked = false;
            //    dateTimePickerNgayKetThuc.Checked = false;
            //}
        }
        private void dateTimePickerNgayBatDau_ValueChanged(object sender, EventArgs e)
        {
            //if (dateTimePickerNgayBatDau.Checked)
            //{
            //    dateTimePickerNgayTao.Checked = false;
            //    dateTimePickerNgayKetThuc.Checked = false;
            //}
        }
        private void dateTimePickerNgayKetThuc_ValueChanged(object sender, EventArgs e)
        {
            //if (dateTimePickerNgayKetThuc.Checked)
            //{
            //    dateTimePickerNgayBatDau.Checked = false;
            //    dateTimePickerNgayTao.Checked = false;
            //}
        }

        // Phương thức
        private void LoadNotificationsToDataGridView()
        {
            int userID = CurrentUser.UserID;

            // Lấy danh sách tất cả và danh sách chưa đọc
            var danhSachTatCa = NotificationBLL.GetNotificationsByUserID(userID);
            var danhSachChuaDoc = NotificationBLL.GetUnreadNotificationsByUserID(userID);

            // Xóa dữ liệu cũ
            dataGridViewTatCaThongBao.Rows.Clear();
            dataGridViewThongBaoChuaDoc.Rows.Clear();

            // Load tất cả thông báo
            foreach (var n in danhSachTatCa)
            {
                dataGridViewTatCaThongBao.Rows.Add(
                    n.NotificationSubject,
                    n.NotificationBody,
                    DisplayCorrespondingTime(n.NotificationTimestamp)
                );
            }

            // Load thông báo chưa đọc
            foreach (var n in danhSachChuaDoc)
            {
                dataGridViewThongBaoChuaDoc.Rows.Add(
                    n.NotificationID,
                    n.NotificationSubject,
                    n.NotificationBody,
                    DisplayCorrespondingTime(n.NotificationTimestamp)
                );
            }
        }
        private string DisplayCorrespondingTime(DateTime time)
        {
            TimeSpan span = DateTime.Now - time;

            if (span.TotalMinutes < 1)
                return "Vừa xong";
            if (span.TotalMinutes < 60)
                return $"{(int)span.TotalMinutes} phút trước";
            if (span.TotalHours < 24)
                return $"{(int)span.TotalHours} giờ trước";
            if (span.TotalDays < 7)
                return $"{(int)span.TotalDays} ngày trước";
            return time.ToString("dd/MM/yyyy");
        }

        private void RemoveCurrentUserControlFromPanel()
        {
            var uc = panelMain.Controls.OfType<UserControl>().FirstOrDefault();
            if (uc != null)
                panelMain.Controls.Remove(uc);
            panelMain.Controls.Remove(labelVer);
        }

    }
}
