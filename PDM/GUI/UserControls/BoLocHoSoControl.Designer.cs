namespace PDM.GUI.UserControls
{
    partial class BoLocHoSoControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelNgayHetHan = new System.Windows.Forms.Label();
            this.labelNgayPhatHanh = new System.Windows.Forms.Label();
            this.labelNgayTao = new System.Windows.Forms.Label();
            this.dateTimePickerNgayHetHan = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerNgayPhatHanh = new System.Windows.Forms.DateTimePicker();
            this.labelTrangThai = new System.Windows.Forms.Label();
            this.dateTimePickerNgayTao = new System.Windows.Forms.DateTimePicker();
            this.comboBoxTrangThai = new System.Windows.Forms.ComboBox();
            this.labelLoaiHoSo = new System.Windows.Forms.Label();
            this.comboBoxLoaiHoSo = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // labelNgayHetHan
            // 
            this.labelNgayHetHan.AutoSize = true;
            this.labelNgayHetHan.Location = new System.Drawing.Point(24, 153);
            this.labelNgayHetHan.Margin = new System.Windows.Forms.Padding(35, 32, 0, 0);
            this.labelNgayHetHan.Name = "labelNgayHetHan";
            this.labelNgayHetHan.Size = new System.Drawing.Size(83, 14);
            this.labelNgayHetHan.TabIndex = 23;
            this.labelNgayHetHan.Text = "Ngày hết hạn:";
            // 
            // labelNgayPhatHanh
            // 
            this.labelNgayPhatHanh.AutoSize = true;
            this.labelNgayPhatHanh.Location = new System.Drawing.Point(10, 125);
            this.labelNgayPhatHanh.Margin = new System.Windows.Forms.Padding(35, 32, 0, 0);
            this.labelNgayPhatHanh.Name = "labelNgayPhatHanh";
            this.labelNgayPhatHanh.Size = new System.Drawing.Size(98, 14);
            this.labelNgayPhatHanh.TabIndex = 22;
            this.labelNgayPhatHanh.Text = "Ngày phát hành:";
            // 
            // labelNgayTao
            // 
            this.labelNgayTao.AutoSize = true;
            this.labelNgayTao.Location = new System.Drawing.Point(47, 97);
            this.labelNgayTao.Margin = new System.Windows.Forms.Padding(35, 32, 0, 0);
            this.labelNgayTao.Name = "labelNgayTao";
            this.labelNgayTao.Size = new System.Drawing.Size(60, 14);
            this.labelNgayTao.TabIndex = 21;
            this.labelNgayTao.Text = "Ngày tạo:";
            // 
            // dateTimePickerNgayHetHan
            // 
            this.dateTimePickerNgayHetHan.Checked = false;
            this.dateTimePickerNgayHetHan.Location = new System.Drawing.Point(121, 147);
            this.dateTimePickerNgayHetHan.Margin = new System.Windows.Forms.Padding(4, 3, 4, 35);
            this.dateTimePickerNgayHetHan.Name = "dateTimePickerNgayHetHan";
            this.dateTimePickerNgayHetHan.ShowCheckBox = true;
            this.dateTimePickerNgayHetHan.Size = new System.Drawing.Size(233, 22);
            this.dateTimePickerNgayHetHan.TabIndex = 20;
            this.dateTimePickerNgayHetHan.ValueChanged += new System.EventHandler(this.dateTimePickerNgayHetHan_ValueChanged);
            // 
            // dateTimePickerNgayPhatHanh
            // 
            this.dateTimePickerNgayPhatHanh.Checked = false;
            this.dateTimePickerNgayPhatHanh.Location = new System.Drawing.Point(121, 119);
            this.dateTimePickerNgayPhatHanh.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dateTimePickerNgayPhatHanh.Name = "dateTimePickerNgayPhatHanh";
            this.dateTimePickerNgayPhatHanh.ShowCheckBox = true;
            this.dateTimePickerNgayPhatHanh.Size = new System.Drawing.Size(233, 22);
            this.dateTimePickerNgayPhatHanh.TabIndex = 19;
            this.dateTimePickerNgayPhatHanh.ValueChanged += new System.EventHandler(this.dateTimePickerNgayPhatHanh_ValueChanged);
            // 
            // labelTrangThai
            // 
            this.labelTrangThai.AutoSize = true;
            this.labelTrangThai.Location = new System.Drawing.Point(42, 66);
            this.labelTrangThai.Margin = new System.Windows.Forms.Padding(35, 22, 0, 0);
            this.labelTrangThai.Name = "labelTrangThai";
            this.labelTrangThai.Size = new System.Drawing.Size(66, 14);
            this.labelTrangThai.TabIndex = 18;
            this.labelTrangThai.Text = "Trạng thái:";
            // 
            // dateTimePickerNgayTao
            // 
            this.dateTimePickerNgayTao.Checked = false;
            this.dateTimePickerNgayTao.Location = new System.Drawing.Point(121, 91);
            this.dateTimePickerNgayTao.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dateTimePickerNgayTao.Name = "dateTimePickerNgayTao";
            this.dateTimePickerNgayTao.ShowCheckBox = true;
            this.dateTimePickerNgayTao.Size = new System.Drawing.Size(233, 22);
            this.dateTimePickerNgayTao.TabIndex = 17;
            this.dateTimePickerNgayTao.Value = new System.DateTime(2025, 5, 11, 0, 17, 45, 0);
            this.dateTimePickerNgayTao.ValueChanged += new System.EventHandler(this.dateTimePickerNgayTao_ValueChanged);
            // 
            // comboBoxTrangThai
            // 
            this.comboBoxTrangThai.FormattingEnabled = true;
            this.comboBoxTrangThai.Location = new System.Drawing.Point(121, 63);
            this.comboBoxTrangThai.Name = "comboBoxTrangThai";
            this.comboBoxTrangThai.Size = new System.Drawing.Size(233, 22);
            this.comboBoxTrangThai.TabIndex = 16;
            // 
            // labelLoaiHoSo
            // 
            this.labelLoaiHoSo.AutoSize = true;
            this.labelLoaiHoSo.Location = new System.Drawing.Point(41, 38);
            this.labelLoaiHoSo.Margin = new System.Windows.Forms.Padding(35, 22, 0, 0);
            this.labelLoaiHoSo.Name = "labelLoaiHoSo";
            this.labelLoaiHoSo.Size = new System.Drawing.Size(66, 14);
            this.labelLoaiHoSo.TabIndex = 24;
            this.labelLoaiHoSo.Text = "Loại hồ sơ:";
            // 
            // comboBoxLoaiHoSo
            // 
            this.comboBoxLoaiHoSo.FormattingEnabled = true;
            this.comboBoxLoaiHoSo.Location = new System.Drawing.Point(121, 35);
            this.comboBoxLoaiHoSo.Margin = new System.Windows.Forms.Padding(0, 35, 30, 3);
            this.comboBoxLoaiHoSo.Name = "comboBoxLoaiHoSo";
            this.comboBoxLoaiHoSo.Size = new System.Drawing.Size(233, 22);
            this.comboBoxLoaiHoSo.TabIndex = 25;
            // 
            // BoLocHoSoControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.comboBoxLoaiHoSo);
            this.Controls.Add(this.labelLoaiHoSo);
            this.Controls.Add(this.labelNgayHetHan);
            this.Controls.Add(this.labelNgayPhatHanh);
            this.Controls.Add(this.labelNgayTao);
            this.Controls.Add(this.dateTimePickerNgayHetHan);
            this.Controls.Add(this.dateTimePickerNgayPhatHanh);
            this.Controls.Add(this.labelTrangThai);
            this.Controls.Add(this.dateTimePickerNgayTao);
            this.Controls.Add(this.comboBoxTrangThai);
            this.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "BoLocHoSoControl";
            this.Size = new System.Drawing.Size(378, 208);
            this.Load += new System.EventHandler(this.BoLocHoSoControl_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelNgayHetHan;
        private System.Windows.Forms.Label labelNgayPhatHanh;
        private System.Windows.Forms.Label labelNgayTao;
        private System.Windows.Forms.DateTimePicker dateTimePickerNgayHetHan;
        private System.Windows.Forms.DateTimePicker dateTimePickerNgayPhatHanh;
        private System.Windows.Forms.Label labelTrangThai;
        private System.Windows.Forms.DateTimePicker dateTimePickerNgayTao;
        private System.Windows.Forms.ComboBox comboBoxTrangThai;
        private System.Windows.Forms.Label labelLoaiHoSo;
        private System.Windows.Forms.ComboBox comboBoxLoaiHoSo;
    }
}
