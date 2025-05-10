namespace PDM
{
    partial class FormKhongTheDangNhap1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormKhongTheDangNhap1));
            this.panelMain = new System.Windows.Forms.Panel();
            this.labelThongBaoLoi = new System.Windows.Forms.Label();
            this.labelNoiDung = new System.Windows.Forms.Label();
            this.labelNhapEmail = new System.Windows.Forms.Label();
            this.buttonQuayLai = new System.Windows.Forms.Button();
            this.buttonGuiMa = new System.Windows.Forms.Button();
            this.panelEmail = new System.Windows.Forms.Panel();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.pictureBoxKhongTheDangNhap = new System.Windows.Forms.PictureBox();
            this.panelMain.SuspendLayout();
            this.panelEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKhongTheDangNhap)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.labelThongBaoLoi);
            this.panelMain.Controls.Add(this.labelNoiDung);
            this.panelMain.Controls.Add(this.labelNhapEmail);
            this.panelMain.Controls.Add(this.buttonQuayLai);
            this.panelMain.Controls.Add(this.buttonGuiMa);
            this.panelMain.Controls.Add(this.panelEmail);
            this.panelMain.Controls.Add(this.pictureBoxKhongTheDangNhap);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(157, 0, 0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(434, 561);
            this.panelMain.TabIndex = 5;
            // 
            // labelThongBaoLoi
            // 
            this.labelThongBaoLoi.ForeColor = System.Drawing.Color.Red;
            this.labelThongBaoLoi.Location = new System.Drawing.Point(92, 322);
            this.labelThongBaoLoi.Margin = new System.Windows.Forms.Padding(10);
            this.labelThongBaoLoi.Name = "labelThongBaoLoi";
            this.labelThongBaoLoi.Size = new System.Drawing.Size(250, 20);
            this.labelThongBaoLoi.TabIndex = 13;
            this.labelThongBaoLoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelNoiDung
            // 
            this.labelNoiDung.AutoSize = true;
            this.labelNoiDung.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.labelNoiDung.Location = new System.Drawing.Point(109, 206);
            this.labelNoiDung.Margin = new System.Windows.Forms.Padding(109, 3, 3, 3);
            this.labelNoiDung.Name = "labelNoiDung";
            this.labelNoiDung.Size = new System.Drawing.Size(247, 51);
            this.labelNoiDung.TabIndex = 12;
            this.labelNoiDung.Text = "Nhập email của bạn để được gửi \r\nmã xác nhận thay đổi mật khẩu\r\n\r\n";
            this.labelNoiDung.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelNhapEmail
            // 
            this.labelNhapEmail.AutoSize = true;
            this.labelNhapEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.labelNhapEmail.Location = new System.Drawing.Point(165, 184);
            this.labelNhapEmail.Margin = new System.Windows.Forms.Padding(165, 10, 165, 0);
            this.labelNhapEmail.Name = "labelNhapEmail";
            this.labelNhapEmail.Size = new System.Drawing.Size(116, 20);
            this.labelNhapEmail.TabIndex = 11;
            this.labelNhapEmail.Text = "NHẬP EMAIL";
            this.labelNhapEmail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.buttonGuiMa.Location = new System.Drawing.Point(92, 398);
            this.buttonGuiMa.Name = "buttonGuiMa";
            this.buttonGuiMa.Size = new System.Drawing.Size(250, 50);
            this.buttonGuiMa.TabIndex = 7;
            this.buttonGuiMa.Text = "GỬI MÃ QUA EMAIL";
            this.buttonGuiMa.UseVisualStyleBackColor = false;
            this.buttonGuiMa.Click += new System.EventHandler(this.buttonGuiMa_Click);
            // 
            // panelEmail
            // 
            this.panelEmail.BackColor = System.Drawing.Color.Gainsboro;
            this.panelEmail.Controls.Add(this.textBoxEmail);
            this.panelEmail.Location = new System.Drawing.Point(92, 262);
            this.panelEmail.Margin = new System.Windows.Forms.Padding(92, 20, 92, 3);
            this.panelEmail.Name = "panelEmail";
            this.panelEmail.Size = new System.Drawing.Size(250, 50);
            this.panelEmail.TabIndex = 4;
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.BackColor = System.Drawing.Color.Gainsboro;
            this.textBoxEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxEmail.ForeColor = System.Drawing.Color.Gray;
            this.textBoxEmail.Location = new System.Drawing.Point(11, 15);
            this.textBoxEmail.Margin = new System.Windows.Forms.Padding(15);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(224, 19);
            this.textBoxEmail.TabIndex = 2;
            this.textBoxEmail.Text = "Email";
            this.textBoxEmail.Enter += new System.EventHandler(this.textBoxEmail_Enter);
            this.textBoxEmail.Leave += new System.EventHandler(this.textBoxEmail_Leave);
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
            // FormKhongTheDangNhap1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 561);
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "FormKhongTheDangNhap1";
            this.Text = "Không thể đăng nhập";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panelEmail.ResumeLayout(false);
            this.panelEmail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKhongTheDangNhap)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button buttonGuiMa;
        private System.Windows.Forms.Panel panelEmail;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.PictureBox pictureBoxKhongTheDangNhap;
        private System.Windows.Forms.Button buttonQuayLai;
        private System.Windows.Forms.Label labelNhapEmail;
        private System.Windows.Forms.Label labelNoiDung;
        private System.Windows.Forms.Label labelThongBaoLoi;
    }
}