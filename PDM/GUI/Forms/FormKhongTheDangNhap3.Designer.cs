namespace PDM
{
    partial class FormKhongTheDangNhap3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormKhongTheDangNhap3));
            this.panelMain = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBoxNhapLaiMatKhauMoi = new System.Windows.Forms.TextBox();
            this.labelThongBaoLoi = new System.Windows.Forms.Label();
            this.labelDoiMatKhau = new System.Windows.Forms.Label();
            this.buttonQuayLai = new System.Windows.Forms.Button();
            this.buttonGuiMa = new System.Windows.Forms.Button();
            this.panelEmail = new System.Windows.Forms.Panel();
            this.textBoxMatKhauMoi = new System.Windows.Forms.TextBox();
            this.pictureBoxKhongTheDangNhap = new System.Windows.Forms.PictureBox();
            this.panelMain.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKhongTheDangNhap)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.label2);
            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Controls.Add(this.panel1);
            this.panelMain.Controls.Add(this.labelThongBaoLoi);
            this.panelMain.Controls.Add(this.labelDoiMatKhau);
            this.panelMain.Controls.Add(this.buttonQuayLai);
            this.panelMain.Controls.Add(this.buttonGuiMa);
            this.panelMain.Controls.Add(this.panelEmail);
            this.panelMain.Controls.Add(this.pictureBoxKhongTheDangNhap);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(157, 0, 0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(434, 561);
            this.panelMain.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(92, 303);
            this.label2.Margin = new System.Windows.Forms.Padding(0, 15, 0, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(148, 17);
            this.label2.TabIndex = 16;
            this.label2.Text = "Xác nhận lại mật khẩu";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.Location = new System.Drawing.Point(92, 218);
            this.label1.Margin = new System.Windows.Forms.Padding(0, 15, 0, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 17);
            this.label1.TabIndex = 15;
            this.label1.Text = "Mật khẩu mới";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gainsboro;
            this.panel1.Controls.Add(this.textBoxNhapLaiMatKhauMoi);
            this.panel1.Location = new System.Drawing.Point(92, 325);
            this.panel1.Margin = new System.Windows.Forms.Padding(92, 20, 92, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(250, 50);
            this.panel1.TabIndex = 5;
            // 
            // textBoxNhapLaiMatKhauMoi
            // 
            this.textBoxNhapLaiMatKhauMoi.BackColor = System.Drawing.Color.Gainsboro;
            this.textBoxNhapLaiMatKhauMoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxNhapLaiMatKhauMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNhapLaiMatKhauMoi.ForeColor = System.Drawing.Color.Gray;
            this.textBoxNhapLaiMatKhauMoi.Location = new System.Drawing.Point(11, 15);
            this.textBoxNhapLaiMatKhauMoi.Margin = new System.Windows.Forms.Padding(15);
            this.textBoxNhapLaiMatKhauMoi.Name = "textBoxNhapLaiMatKhauMoi";
            this.textBoxNhapLaiMatKhauMoi.Size = new System.Drawing.Size(224, 19);
            this.textBoxNhapLaiMatKhauMoi.TabIndex = 2;
            this.textBoxNhapLaiMatKhauMoi.Text = "Nhập lại mật khẩu mới";
            this.textBoxNhapLaiMatKhauMoi.Enter += new System.EventHandler(this.textBoxNhapLaiMatKhauMoi_Enter);
            this.textBoxNhapLaiMatKhauMoi.Leave += new System.EventHandler(this.textBoxNhapLaiMatKhauMoi_Leave);
            // 
            // labelThongBaoLoi
            // 
            this.labelThongBaoLoi.ForeColor = System.Drawing.Color.Red;
            this.labelThongBaoLoi.Location = new System.Drawing.Point(92, 388);
            this.labelThongBaoLoi.Margin = new System.Windows.Forms.Padding(10);
            this.labelThongBaoLoi.Name = "labelThongBaoLoi";
            this.labelThongBaoLoi.Size = new System.Drawing.Size(250, 20);
            this.labelThongBaoLoi.TabIndex = 13;
            this.labelThongBaoLoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelDoiMatKhau
            // 
            this.labelDoiMatKhau.AutoSize = true;
            this.labelDoiMatKhau.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.labelDoiMatKhau.Location = new System.Drawing.Point(157, 184);
            this.labelDoiMatKhau.Margin = new System.Windows.Forms.Padding(157, 10, 0, 0);
            this.labelDoiMatKhau.Name = "labelDoiMatKhau";
            this.labelDoiMatKhau.Size = new System.Drawing.Size(136, 20);
            this.labelDoiMatKhau.TabIndex = 11;
            this.labelDoiMatKhau.Text = "ĐỔI MẬT KHẨU";
            this.labelDoiMatKhau.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonQuayLai
            // 
            this.buttonQuayLai.BackColor = System.Drawing.Color.Gainsboro;
            this.buttonQuayLai.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonQuayLai.FlatAppearance.BorderSize = 0;
            this.buttonQuayLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonQuayLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonQuayLai.Location = new System.Drawing.Point(0, 531);
            this.buttonQuayLai.Margin = new System.Windows.Forms.Padding(0);
            this.buttonQuayLai.Name = "buttonQuayLai";
            this.buttonQuayLai.Size = new System.Drawing.Size(434, 30);
            this.buttonQuayLai.TabIndex = 8;
            this.buttonQuayLai.Text = "Quay lại";
            this.buttonQuayLai.UseVisualStyleBackColor = false;
            this.buttonQuayLai.Click += new System.EventHandler(this.buttonQuayLai_Click);
            // 
            // buttonGuiMa
            // 
            this.buttonGuiMa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(141)))), ((int)(((byte)(160)))));
            this.buttonGuiMa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonGuiMa.ForeColor = System.Drawing.Color.White;
            this.buttonGuiMa.Location = new System.Drawing.Point(92, 421);
            this.buttonGuiMa.Name = "buttonGuiMa";
            this.buttonGuiMa.Size = new System.Drawing.Size(250, 50);
            this.buttonGuiMa.TabIndex = 7;
            this.buttonGuiMa.Text = "XÁC NHẬN";
            this.buttonGuiMa.UseVisualStyleBackColor = false;
            this.buttonGuiMa.Click += new System.EventHandler(this.buttonGuiMa_Click);
            // 
            // panelEmail
            // 
            this.panelEmail.BackColor = System.Drawing.Color.Gainsboro;
            this.panelEmail.Controls.Add(this.textBoxMatKhauMoi);
            this.panelEmail.Location = new System.Drawing.Point(92, 240);
            this.panelEmail.Margin = new System.Windows.Forms.Padding(0, 15, 0, 15);
            this.panelEmail.Name = "panelEmail";
            this.panelEmail.Size = new System.Drawing.Size(250, 50);
            this.panelEmail.TabIndex = 4;
            // 
            // textBoxMatKhauMoi
            // 
            this.textBoxMatKhauMoi.BackColor = System.Drawing.Color.Gainsboro;
            this.textBoxMatKhauMoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxMatKhauMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMatKhauMoi.ForeColor = System.Drawing.Color.Gray;
            this.textBoxMatKhauMoi.Location = new System.Drawing.Point(11, 15);
            this.textBoxMatKhauMoi.Margin = new System.Windows.Forms.Padding(15);
            this.textBoxMatKhauMoi.Name = "textBoxMatKhauMoi";
            this.textBoxMatKhauMoi.Size = new System.Drawing.Size(224, 19);
            this.textBoxMatKhauMoi.TabIndex = 2;
            this.textBoxMatKhauMoi.Text = "Mật khẩu mới";
            this.textBoxMatKhauMoi.Enter += new System.EventHandler(this.textBoxMatKhauMoi_Enter);
            this.textBoxMatKhauMoi.Leave += new System.EventHandler(this.textBoxMatKhauMoi_Leave);
            // 
            // pictureBoxKhongTheDangNhap
            // 
            this.pictureBoxKhongTheDangNhap.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxKhongTheDangNhap.Image")));
            this.pictureBoxKhongTheDangNhap.Location = new System.Drawing.Point(157, 54);
            this.pictureBoxKhongTheDangNhap.Margin = new System.Windows.Forms.Padding(157, 45, 157, 0);
            this.pictureBoxKhongTheDangNhap.Name = "pictureBoxKhongTheDangNhap";
            this.pictureBoxKhongTheDangNhap.Size = new System.Drawing.Size(120, 120);
            this.pictureBoxKhongTheDangNhap.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxKhongTheDangNhap.TabIndex = 0;
            this.pictureBoxKhongTheDangNhap.TabStop = false;
            // 
            // FormKhongTheDangNhap3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 561);
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "FormKhongTheDangNhap3";
            this.Text = "Không thể đăng nhập";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelEmail.ResumeLayout(false);
            this.panelEmail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKhongTheDangNhap)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label labelThongBaoLoi;
        private System.Windows.Forms.Label labelDoiMatKhau;
        private System.Windows.Forms.Button buttonQuayLai;
        private System.Windows.Forms.Button buttonGuiMa;
        private System.Windows.Forms.Panel panelEmail;
        private System.Windows.Forms.TextBox textBoxMatKhauMoi;
        private System.Windows.Forms.PictureBox pictureBoxKhongTheDangNhap;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBoxNhapLaiMatKhauMoi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}