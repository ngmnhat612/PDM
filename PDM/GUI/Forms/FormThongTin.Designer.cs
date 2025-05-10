namespace PDM
{
    partial class FormThongTin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormThongTin));
            this.buttonXacNhanThongTin = new System.Windows.Forms.Button();
            this.textBoxHoTen = new System.Windows.Forms.TextBox();
            this.buttonCapNhatThongTinCaNhan = new System.Windows.Forms.Button();
            this.labelHoTen = new System.Windows.Forms.Label();
            this.groupBoxThongTinTaiKhoan = new System.Windows.Forms.GroupBox();
            this.buttonThayDoiMatKhau = new System.Windows.Forms.Button();
            this.textBoxLoaiNguoiDung = new System.Windows.Forms.TextBox();
            this.textBoxQuyenHeThong = new System.Windows.Forms.TextBox();
            this.textBoxChucVu = new System.Windows.Forms.TextBox();
            this.textBoxPhongBan = new System.Windows.Forms.TextBox();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.labelLoaiNguoiDung = new System.Windows.Forms.Label();
            this.labelQuyenHeThong = new System.Windows.Forms.Label();
            this.labelPhongBan = new System.Windows.Forms.Label();
            this.labelChucVu = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.buttonQuayLai = new System.Windows.Forms.Button();
            this.buttonXacNhanMatKhauMoi = new System.Windows.Forms.Button();
            this.textBoxNhapLaiMatKhauMoi = new System.Windows.Forms.TextBox();
            this.textBoxMatKhauMoi = new System.Windows.Forms.TextBox();
            this.labelNhapLaiMatKhauMoi = new System.Windows.Forms.Label();
            this.labelMatKhauMoi = new System.Windows.Forms.Label();
            this.labelNgayHetHan = new System.Windows.Forms.Label();
            this.textBoxNgayHetHan = new System.Windows.Forms.TextBox();
            this.groupBoxThongTinTaiKhoan.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonXacNhanThongTin
            // 
            this.buttonXacNhanThongTin.Location = new System.Drawing.Point(297, 223);
            this.buttonXacNhanThongTin.Name = "buttonXacNhanThongTin";
            this.buttonXacNhanThongTin.Size = new System.Drawing.Size(94, 26);
            this.buttonXacNhanThongTin.TabIndex = 8;
            this.buttonXacNhanThongTin.Text = "Xác nhận";
            this.buttonXacNhanThongTin.UseVisualStyleBackColor = true;
            this.buttonXacNhanThongTin.Click += new System.EventHandler(this.buttonXacNhanThongTin_Click);
            // 
            // textBoxHoTen
            // 
            this.textBoxHoTen.Location = new System.Drawing.Point(138, 27);
            this.textBoxHoTen.Name = "textBoxHoTen";
            this.textBoxHoTen.ReadOnly = true;
            this.textBoxHoTen.Size = new System.Drawing.Size(253, 22);
            this.textBoxHoTen.TabIndex = 4;
            // 
            // buttonCapNhatThongTinCaNhan
            // 
            this.buttonCapNhatThongTinCaNhan.Location = new System.Drawing.Point(138, 223);
            this.buttonCapNhatThongTinCaNhan.Name = "buttonCapNhatThongTinCaNhan";
            this.buttonCapNhatThongTinCaNhan.Size = new System.Drawing.Size(154, 26);
            this.buttonCapNhatThongTinCaNhan.TabIndex = 3;
            this.buttonCapNhatThongTinCaNhan.Text = "Cập nhật thông tin";
            this.buttonCapNhatThongTinCaNhan.UseVisualStyleBackColor = true;
            this.buttonCapNhatThongTinCaNhan.Click += new System.EventHandler(this.buttonCapNhatThongTinCaNhan_Click);
            // 
            // labelHoTen
            // 
            this.labelHoTen.AutoSize = true;
            this.labelHoTen.Location = new System.Drawing.Point(25, 30);
            this.labelHoTen.Margin = new System.Windows.Forms.Padding(11, 5, 6, 5);
            this.labelHoTen.Name = "labelHoTen";
            this.labelHoTen.Size = new System.Drawing.Size(46, 14);
            this.labelHoTen.TabIndex = 0;
            this.labelHoTen.Text = "Họ tên:";
            // 
            // groupBoxThongTinTaiKhoan
            // 
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.textBoxNgayHetHan);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.labelNgayHetHan);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.buttonXacNhanThongTin);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.buttonThayDoiMatKhau);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.textBoxLoaiNguoiDung);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.buttonCapNhatThongTinCaNhan);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.textBoxHoTen);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.textBoxQuyenHeThong);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.textBoxChucVu);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.textBoxPhongBan);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.labelHoTen);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.textBoxEmail);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.labelLoaiNguoiDung);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.labelQuyenHeThong);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.labelPhongBan);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.labelChucVu);
            this.groupBoxThongTinTaiKhoan.Controls.Add(this.labelEmail);
            this.groupBoxThongTinTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxThongTinTaiKhoan.Location = new System.Drawing.Point(0, 0);
            this.groupBoxThongTinTaiKhoan.Name = "groupBoxThongTinTaiKhoan";
            this.groupBoxThongTinTaiKhoan.Size = new System.Drawing.Size(422, 291);
            this.groupBoxThongTinTaiKhoan.TabIndex = 1;
            this.groupBoxThongTinTaiKhoan.TabStop = false;
            this.groupBoxThongTinTaiKhoan.Text = "Thông tin tài khoản";
            // 
            // buttonThayDoiMatKhau
            // 
            this.buttonThayDoiMatKhau.Location = new System.Drawing.Point(138, 255);
            this.buttonThayDoiMatKhau.Name = "buttonThayDoiMatKhau";
            this.buttonThayDoiMatKhau.Size = new System.Drawing.Size(253, 26);
            this.buttonThayDoiMatKhau.TabIndex = 9;
            this.buttonThayDoiMatKhau.Text = "Thay đổi mật khẩu";
            this.buttonThayDoiMatKhau.UseVisualStyleBackColor = true;
            this.buttonThayDoiMatKhau.Click += new System.EventHandler(this.buttonThayDoiMatKhau_Click);
            // 
            // textBoxLoaiNguoiDung
            // 
            this.textBoxLoaiNguoiDung.Location = new System.Drawing.Point(138, 83);
            this.textBoxLoaiNguoiDung.Margin = new System.Windows.Forms.Padding(11, 3, 3, 3);
            this.textBoxLoaiNguoiDung.Name = "textBoxLoaiNguoiDung";
            this.textBoxLoaiNguoiDung.ReadOnly = true;
            this.textBoxLoaiNguoiDung.Size = new System.Drawing.Size(253, 22);
            this.textBoxLoaiNguoiDung.TabIndex = 15;
            // 
            // textBoxQuyenHeThong
            // 
            this.textBoxQuyenHeThong.Location = new System.Drawing.Point(138, 195);
            this.textBoxQuyenHeThong.Name = "textBoxQuyenHeThong";
            this.textBoxQuyenHeThong.ReadOnly = true;
            this.textBoxQuyenHeThong.Size = new System.Drawing.Size(253, 22);
            this.textBoxQuyenHeThong.TabIndex = 14;
            // 
            // textBoxChucVu
            // 
            this.textBoxChucVu.Location = new System.Drawing.Point(138, 139);
            this.textBoxChucVu.Name = "textBoxChucVu";
            this.textBoxChucVu.ReadOnly = true;
            this.textBoxChucVu.Size = new System.Drawing.Size(253, 22);
            this.textBoxChucVu.TabIndex = 13;
            // 
            // textBoxPhongBan
            // 
            this.textBoxPhongBan.Location = new System.Drawing.Point(138, 111);
            this.textBoxPhongBan.Name = "textBoxPhongBan";
            this.textBoxPhongBan.ReadOnly = true;
            this.textBoxPhongBan.Size = new System.Drawing.Size(253, 22);
            this.textBoxPhongBan.TabIndex = 12;
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Location = new System.Drawing.Point(138, 55);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.ReadOnly = true;
            this.textBoxEmail.Size = new System.Drawing.Size(253, 22);
            this.textBoxEmail.TabIndex = 7;
            // 
            // labelLoaiNguoiDung
            // 
            this.labelLoaiNguoiDung.AutoSize = true;
            this.labelLoaiNguoiDung.Location = new System.Drawing.Point(25, 86);
            this.labelLoaiNguoiDung.Margin = new System.Windows.Forms.Padding(11, 5, 6, 5);
            this.labelLoaiNguoiDung.Name = "labelLoaiNguoiDung";
            this.labelLoaiNguoiDung.Size = new System.Drawing.Size(98, 14);
            this.labelLoaiNguoiDung.TabIndex = 11;
            this.labelLoaiNguoiDung.Text = "Loại người dùng:";
            // 
            // labelQuyenHeThong
            // 
            this.labelQuyenHeThong.AutoSize = true;
            this.labelQuyenHeThong.Location = new System.Drawing.Point(25, 198);
            this.labelQuyenHeThong.Margin = new System.Windows.Forms.Padding(11, 5, 6, 5);
            this.labelQuyenHeThong.Name = "labelQuyenHeThong";
            this.labelQuyenHeThong.Size = new System.Drawing.Size(95, 14);
            this.labelQuyenHeThong.TabIndex = 10;
            this.labelQuyenHeThong.Text = "Quyền hệ thống:";
            // 
            // labelPhongBan
            // 
            this.labelPhongBan.AutoSize = true;
            this.labelPhongBan.Location = new System.Drawing.Point(25, 114);
            this.labelPhongBan.Margin = new System.Windows.Forms.Padding(11, 5, 6, 5);
            this.labelPhongBan.Name = "labelPhongBan";
            this.labelPhongBan.Size = new System.Drawing.Size(70, 14);
            this.labelPhongBan.TabIndex = 9;
            this.labelPhongBan.Text = "Phòng ban:";
            // 
            // labelChucVu
            // 
            this.labelChucVu.AutoSize = true;
            this.labelChucVu.Location = new System.Drawing.Point(25, 142);
            this.labelChucVu.Margin = new System.Windows.Forms.Padding(11, 5, 6, 5);
            this.labelChucVu.Name = "labelChucVu";
            this.labelChucVu.Size = new System.Drawing.Size(54, 14);
            this.labelChucVu.TabIndex = 8;
            this.labelChucVu.Text = "Chức vụ:";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Location = new System.Drawing.Point(25, 58);
            this.labelEmail.Margin = new System.Windows.Forms.Padding(11, 5, 6, 5);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(41, 14);
            this.labelEmail.TabIndex = 7;
            this.labelEmail.Text = "Email:";
            // 
            // buttonQuayLai
            // 
            this.buttonQuayLai.Location = new System.Drawing.Point(0, 0);
            this.buttonQuayLai.Name = "buttonQuayLai";
            this.buttonQuayLai.Size = new System.Drawing.Size(75, 23);
            this.buttonQuayLai.TabIndex = 0;
            // 
            // buttonXacNhanMatKhauMoi
            // 
            this.buttonXacNhanMatKhauMoi.Location = new System.Drawing.Point(171, 86);
            this.buttonXacNhanMatKhauMoi.Name = "buttonXacNhanMatKhauMoi";
            this.buttonXacNhanMatKhauMoi.Size = new System.Drawing.Size(90, 26);
            this.buttonXacNhanMatKhauMoi.TabIndex = 9;
            this.buttonXacNhanMatKhauMoi.Text = "Xác nhận";
            this.buttonXacNhanMatKhauMoi.UseVisualStyleBackColor = true;
            // 
            // textBoxNhapLaiMatKhauMoi
            // 
            this.textBoxNhapLaiMatKhauMoi.Location = new System.Drawing.Point(171, 54);
            this.textBoxNhapLaiMatKhauMoi.Name = "textBoxNhapLaiMatKhauMoi";
            this.textBoxNhapLaiMatKhauMoi.Size = new System.Drawing.Size(181, 20);
            this.textBoxNhapLaiMatKhauMoi.TabIndex = 18;
            // 
            // textBoxMatKhauMoi
            // 
            this.textBoxMatKhauMoi.Location = new System.Drawing.Point(171, 21);
            this.textBoxMatKhauMoi.Name = "textBoxMatKhauMoi";
            this.textBoxMatKhauMoi.Size = new System.Drawing.Size(181, 20);
            this.textBoxMatKhauMoi.TabIndex = 16;
            // 
            // labelNhapLaiMatKhauMoi
            // 
            this.labelNhapLaiMatKhauMoi.AutoSize = true;
            this.labelNhapLaiMatKhauMoi.Location = new System.Drawing.Point(24, 57);
            this.labelNhapLaiMatKhauMoi.Margin = new System.Windows.Forms.Padding(10, 5, 5, 5);
            this.labelNhapLaiMatKhauMoi.Name = "labelNhapLaiMatKhauMoi";
            this.labelNhapLaiMatKhauMoi.Size = new System.Drawing.Size(163, 18);
            this.labelNhapLaiMatKhauMoi.TabIndex = 17;
            this.labelNhapLaiMatKhauMoi.Text = "Nhập lại mật khẩu mới:";
            // 
            // labelMatKhauMoi
            // 
            this.labelMatKhauMoi.AutoSize = true;
            this.labelMatKhauMoi.Location = new System.Drawing.Point(24, 29);
            this.labelMatKhauMoi.Margin = new System.Windows.Forms.Padding(10, 5, 5, 5);
            this.labelMatKhauMoi.Name = "labelMatKhauMoi";
            this.labelMatKhauMoi.Size = new System.Drawing.Size(104, 18);
            this.labelMatKhauMoi.TabIndex = 16;
            this.labelMatKhauMoi.Text = "Mật khẩu mới:";
            // 
            // labelNgayHetHan
            // 
            this.labelNgayHetHan.AutoSize = true;
            this.labelNgayHetHan.Location = new System.Drawing.Point(25, 170);
            this.labelNgayHetHan.Margin = new System.Windows.Forms.Padding(11, 5, 6, 5);
            this.labelNgayHetHan.Name = "labelNgayHetHan";
            this.labelNgayHetHan.Size = new System.Drawing.Size(83, 14);
            this.labelNgayHetHan.TabIndex = 16;
            this.labelNgayHetHan.Text = "Ngày hết hạn:";
            // 
            // textBoxNgayHetHan
            // 
            this.textBoxNgayHetHan.Location = new System.Drawing.Point(138, 167);
            this.textBoxNgayHetHan.Name = "textBoxNgayHetHan";
            this.textBoxNgayHetHan.ReadOnly = true;
            this.textBoxNgayHetHan.Size = new System.Drawing.Size(253, 22);
            this.textBoxNgayHetHan.TabIndex = 17;
            // 
            // FormThongTin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(422, 291);
            this.Controls.Add(this.groupBoxThongTinTaiKhoan);
            this.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormThongTin";
            this.Text = "Hồ sơ của bạn";
            this.Load += new System.EventHandler(this.FormThongTin_Load);
            this.groupBoxThongTinTaiKhoan.ResumeLayout(false);
            this.groupBoxThongTinTaiKhoan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label labelHoTen;
        private System.Windows.Forms.Button buttonCapNhatThongTinCaNhan;
        private System.Windows.Forms.TextBox textBoxHoTen;
        private System.Windows.Forms.GroupBox groupBoxThongTinTaiKhoan;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelChucVu;
        private System.Windows.Forms.Label labelPhongBan;
        private System.Windows.Forms.Label labelQuyenHeThong;
        private System.Windows.Forms.Label labelLoaiNguoiDung;
        private System.Windows.Forms.TextBox textBoxPhongBan;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.TextBox textBoxChucVu;
        private System.Windows.Forms.TextBox textBoxQuyenHeThong;
        private System.Windows.Forms.TextBox textBoxLoaiNguoiDung;
        private System.Windows.Forms.Button buttonXacNhanThongTin;
        private System.Windows.Forms.Label labelMatKhauMoi;
        private System.Windows.Forms.Label labelNhapLaiMatKhauMoi;
        private System.Windows.Forms.TextBox textBoxMatKhauMoi;
        private System.Windows.Forms.TextBox textBoxNhapLaiMatKhauMoi;
        private System.Windows.Forms.Button buttonXacNhanMatKhauMoi;
        private System.Windows.Forms.Button buttonQuayLai;
        private System.Windows.Forms.Button buttonThayDoiMatKhau;
        private System.Windows.Forms.Label labelNgayHetHan;
        private System.Windows.Forms.TextBox textBoxNgayHetHan;
    }
}