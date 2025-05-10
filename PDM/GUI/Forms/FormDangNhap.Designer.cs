namespace PDM
{
    partial class FormDangNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDangNhap));
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.panelMain = new System.Windows.Forms.Panel();
            this.labelThongBaoLoi = new System.Windows.Forms.Label();
            this.pictureBoxNgonNgu = new System.Windows.Forms.PictureBox();
            this.linkLabelKhongTheDangNhap = new System.Windows.Forms.LinkLabel();
            this.buttonDangNhap = new System.Windows.Forms.Button();
            this.panelMatKhau = new System.Windows.Forms.Panel();
            this.textBoxMatKhau = new System.Windows.Forms.TextBox();
            this.panelEmail = new System.Windows.Forms.Panel();
            this.pictureBoxPDM = new System.Windows.Forms.PictureBox();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxNgonNgu)).BeginInit();
            this.panelMatKhau.SuspendLayout();
            this.panelEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPDM)).BeginInit();
            this.SuspendLayout();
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
            // panelMain
            // 
            this.panelMain.Controls.Add(this.labelThongBaoLoi);
            this.panelMain.Controls.Add(this.pictureBoxNgonNgu);
            this.panelMain.Controls.Add(this.linkLabelKhongTheDangNhap);
            this.panelMain.Controls.Add(this.buttonDangNhap);
            this.panelMain.Controls.Add(this.panelMatKhau);
            this.panelMain.Controls.Add(this.panelEmail);
            this.panelMain.Controls.Add(this.pictureBoxPDM);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(434, 561);
            this.panelMain.TabIndex = 4;
            // 
            // labelThongBaoLoi
            // 
            this.labelThongBaoLoi.ForeColor = System.Drawing.Color.Red;
            this.labelThongBaoLoi.Location = new System.Drawing.Point(92, 330);
            this.labelThongBaoLoi.Margin = new System.Windows.Forms.Padding(10);
            this.labelThongBaoLoi.Name = "labelThongBaoLoi";
            this.labelThongBaoLoi.Size = new System.Drawing.Size(250, 20);
            this.labelThongBaoLoi.TabIndex = 14;
            this.labelThongBaoLoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBoxNgonNgu
            // 
            this.pictureBoxNgonNgu.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBoxNgonNgu.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxNgonNgu.Image")));
            this.pictureBoxNgonNgu.Location = new System.Drawing.Point(402, 12);
            this.pictureBoxNgonNgu.Name = "pictureBoxNgonNgu";
            this.pictureBoxNgonNgu.Size = new System.Drawing.Size(20, 20);
            this.pictureBoxNgonNgu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxNgonNgu.TabIndex = 9;
            this.pictureBoxNgonNgu.TabStop = false;
            // 
            // linkLabelKhongTheDangNhap
            // 
            this.linkLabelKhongTheDangNhap.AutoSize = true;
            this.linkLabelKhongTheDangNhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabelKhongTheDangNhap.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkLabelKhongTheDangNhap.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(83)))), ((int)(((byte)(103)))));
            this.linkLabelKhongTheDangNhap.Location = new System.Drawing.Point(131, 461);
            this.linkLabelKhongTheDangNhap.Margin = new System.Windows.Forms.Padding(131, 10, 131, 0);
            this.linkLabelKhongTheDangNhap.Name = "linkLabelKhongTheDangNhap";
            this.linkLabelKhongTheDangNhap.Size = new System.Drawing.Size(175, 20);
            this.linkLabelKhongTheDangNhap.TabIndex = 8;
            this.linkLabelKhongTheDangNhap.TabStop = true;
            this.linkLabelKhongTheDangNhap.Text = "Không thể đăng nhập ?";
            this.linkLabelKhongTheDangNhap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.linkLabelKhongTheDangNhap.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(83)))), ((int)(((byte)(103)))));
            this.linkLabelKhongTheDangNhap.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelKhongTheDangNhap_LinkClicked);
            // 
            // buttonDangNhap
            // 
            this.buttonDangNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(141)))), ((int)(((byte)(160)))));
            this.buttonDangNhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDangNhap.ForeColor = System.Drawing.Color.White;
            this.buttonDangNhap.Location = new System.Drawing.Point(92, 398);
            this.buttonDangNhap.Name = "buttonDangNhap";
            this.buttonDangNhap.Size = new System.Drawing.Size(250, 50);
            this.buttonDangNhap.TabIndex = 7;
            this.buttonDangNhap.Text = "ĐĂNG NHẬP";
            this.buttonDangNhap.UseVisualStyleBackColor = false;
            this.buttonDangNhap.Click += new System.EventHandler(this.buttonDangNhap_Click);
            // 
            // panelMatKhau
            // 
            this.panelMatKhau.BackColor = System.Drawing.Color.Gainsboro;
            this.panelMatKhau.Controls.Add(this.textBoxMatKhau);
            this.panelMatKhau.Location = new System.Drawing.Point(92, 267);
            this.panelMatKhau.Margin = new System.Windows.Forms.Padding(3, 20, 3, 3);
            this.panelMatKhau.Name = "panelMatKhau";
            this.panelMatKhau.Size = new System.Drawing.Size(250, 50);
            this.panelMatKhau.TabIndex = 4;
            this.panelMatKhau.Click += new System.EventHandler(this.panelMatKhau_Click);
            // 
            // textBoxMatKhau
            // 
            this.textBoxMatKhau.BackColor = System.Drawing.Color.Gainsboro;
            this.textBoxMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxMatKhau.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMatKhau.ForeColor = System.Drawing.Color.Gray;
            this.textBoxMatKhau.Location = new System.Drawing.Point(11, 15);
            this.textBoxMatKhau.Margin = new System.Windows.Forms.Padding(15);
            this.textBoxMatKhau.Name = "textBoxMatKhau";
            this.textBoxMatKhau.Size = new System.Drawing.Size(224, 19);
            this.textBoxMatKhau.TabIndex = 2;
            this.textBoxMatKhau.Text = "Mật khẩu";
            this.textBoxMatKhau.UseSystemPasswordChar = true;
            this.textBoxMatKhau.Enter += new System.EventHandler(this.textBoxMatKhau_Enter);
            this.textBoxMatKhau.Leave += new System.EventHandler(this.textBoxMatKhau_Leave);
            // 
            // panelEmail
            // 
            this.panelEmail.BackColor = System.Drawing.Color.Gainsboro;
            this.panelEmail.Controls.Add(this.textBoxEmail);
            this.panelEmail.Location = new System.Drawing.Point(92, 194);
            this.panelEmail.Margin = new System.Windows.Forms.Padding(3, 20, 3, 3);
            this.panelEmail.Name = "panelEmail";
            this.panelEmail.Size = new System.Drawing.Size(250, 50);
            this.panelEmail.TabIndex = 3;
            this.panelEmail.Click += new System.EventHandler(this.panelEmail_Click);
            // 
            // pictureBoxPDM
            // 
            this.pictureBoxPDM.Image = global::PDM.Properties.Resources.Logo_phần_mềm__Cắt_nền_;
            this.pictureBoxPDM.Location = new System.Drawing.Point(92, 54);
            this.pictureBoxPDM.Margin = new System.Windows.Forms.Padding(92, 45, 92, 0);
            this.pictureBoxPDM.Name = "pictureBoxPDM";
            this.pictureBoxPDM.Size = new System.Drawing.Size(250, 120);
            this.pictureBoxPDM.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBoxPDM.TabIndex = 0;
            this.pictureBoxPDM.TabStop = false;
            // 
            // FormDangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 561);
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FormDangNhap";
            this.Text = "PDM";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxNgonNgu)).EndInit();
            this.panelMatKhau.ResumeLayout(false);
            this.panelMatKhau.PerformLayout();
            this.panelEmail.ResumeLayout(false);
            this.panelEmail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPDM)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxPDM;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelEmail;
        private System.Windows.Forms.Panel panelMatKhau;
        private System.Windows.Forms.TextBox textBoxMatKhau;
        private System.Windows.Forms.Button buttonDangNhap;
        private System.Windows.Forms.LinkLabel linkLabelKhongTheDangNhap;
        private System.Windows.Forms.PictureBox pictureBoxNgonNgu;
        private System.Windows.Forms.Label labelThongBaoLoi;
    }
}