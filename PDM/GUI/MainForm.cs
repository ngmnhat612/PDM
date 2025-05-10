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
    public partial class MainForm : Form
    {
        // Khai báo biến thành viên
        private bool daLoadThongBao = false;
        private bool daDangXuat = false;

        public MainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // FORMLOAD & FORMCLOSING
        private void MainForm_Load(object sender, EventArgs e)
        {
            NotificationBLL.CheckAndSendExpiryWarnings();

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

            // Kết thúc session nếu chưa logout
            SessionManager.KetThucSession();
        }

        // PICTURECLICK
        private void picturePDM_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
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
        private void pictureBoLoc_Click(object sender, EventArgs e)
        {
            panelBoLoc.Visible = !panelBoLoc.Visible;
            panelThongBao.Visible = false;
            flowLayoutPanelNguoiDung.Visible = false;
            panelEmail.Visible = false;
        }
        private void pictureTimKiem_Click(object sender, EventArgs e)
        {
            //danhMucDuAnControl1.SearchProjects(textBoxSearch.Text);
        }

        // BUTTONCLICK
        private void buttonMoi_Click(object sender, EventArgs e)
        {
            flowLayoutPanelMoi.Visible = !flowLayoutPanelMoi.Visible;
        }

        private void buttonDanhMucDuAn_Click(object sender, EventArgs e)
        {
            // Xóa các control cũ trong panelMain
            panelMain.Controls.Clear();
            // Tạo một instance của UserControl
            DanhMucDuAnControl danhMucDuAn = new DanhMucDuAnControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(danhMucDuAn);
            // Gọi method SelectTabPageByName và truyền tên tabPage cần chọn
            danhMucDuAn.SelectTabPageByName("tabPageDanhSachDuAn");
        }
        private void buttonDanhMucHoSo_Click(object sender, EventArgs e)
        {
            // Xóa các control cũ trong panelMain
            panelMain.Controls.Clear();
            // Tạo một instance của UserControl
            DanhMucHoSoControl danhMucHoSo = new DanhMucHoSoControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(danhMucHoSo);
            // Gọi method SelectTabPageByName và truyền tên tabPage cần chọn
            danhMucHoSo.SelectTabPageByName("tabPageDanhSachHoSo");
        }
        private void buttonDanhMucTaiLieu_Click(object sender, EventArgs e)
        {
            // Xóa các control cũ trong panelMain
            panelMain.Controls.Clear();
            // Tạo một instance của UserControl
            DanhMucTaiLieuControl danhMucTaiLieu = new DanhMucTaiLieuControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(danhMucTaiLieu);
            // Gọi method SelectTabPageByName và truyền tên tabPage cần chọn
            danhMucTaiLieu.SelectTabPageByName("tabPageDanhSachTaiLieu");
        }
        private void buttonPheDuyet_Click(object sender, EventArgs e)
        {
            // Xóa các control cũ trong panelMain
            panelMain.Controls.Clear();
            // Tạo một instance của UserControl
            PheDuyetControl pheDuyet = new PheDuyetControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(pheDuyet);
        }
        private void buttonTLQTPD_Click(object sender, EventArgs e)
        {
            // Xóa các control cũ trong panelMain
            panelMain.Controls.Clear();
            // Tạo một instance của UserControl
            ThietLapQuyTrinhPheDuyetControl thietLapQuyTrinhPheDuyet = new ThietLapQuyTrinhPheDuyetControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(thietLapQuyTrinhPheDuyet);
        }
        private void buttonThietLapMa_Click(object sender, EventArgs e)
        {
            // Xóa các control cũ trong panelMain
            panelMain.Controls.Clear();
            // Tạo một instance của UserControl
            ThietLapMaControl thietLapMa = new ThietLapMaControl();
            // Thêm UserControl vào panelMain
            panelMain.Controls.Add(thietLapMa);
        }
        private void buttonQuanLyNguoiDung_Click(object sender, EventArgs e)
        {
            // Xóa các control cũ trong panelMain
            panelMain.Controls.Clear();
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
            SessionManager.KetThucSession();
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

        // Phương thức
        private void LoadNotificationsToDataGridView()
        {
            int userID = CurrentUser.UserID; // Giả định đã có thông tin người dùng hiện tại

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


    }
}
