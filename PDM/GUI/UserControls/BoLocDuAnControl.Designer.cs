namespace PDM.GUI.UserControls
{
    partial class BoLocDuAnControl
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
            this.labelNgayKetThuc = new System.Windows.Forms.Label();
            this.labelNgayBatDau = new System.Windows.Forms.Label();
            this.labelNgayTao = new System.Windows.Forms.Label();
            this.dateTimePickerNgayKetThuc = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerNgayBatDau = new System.Windows.Forms.DateTimePicker();
            this.labelTrangThai = new System.Windows.Forms.Label();
            this.dateTimePickerNgayTao = new System.Windows.Forms.DateTimePicker();
            this.comboBoxTrangThai = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // labelNgayKetThuc
            // 
            this.labelNgayKetThuc.AutoSize = true;
            this.labelNgayKetThuc.Location = new System.Drawing.Point(21, 124);
            this.labelNgayKetThuc.Margin = new System.Windows.Forms.Padding(35, 32, 0, 0);
            this.labelNgayKetThuc.Name = "labelNgayKetThuc";
            this.labelNgayKetThuc.Size = new System.Drawing.Size(85, 14);
            this.labelNgayKetThuc.TabIndex = 15;
            this.labelNgayKetThuc.Text = "Ngày kết thúc:";
            // 
            // labelNgayBatDau
            // 
            this.labelNgayBatDau.AutoSize = true;
            this.labelNgayBatDau.Location = new System.Drawing.Point(22, 96);
            this.labelNgayBatDau.Margin = new System.Windows.Forms.Padding(35, 32, 0, 0);
            this.labelNgayBatDau.Name = "labelNgayBatDau";
            this.labelNgayBatDau.Size = new System.Drawing.Size(84, 14);
            this.labelNgayBatDau.TabIndex = 14;
            this.labelNgayBatDau.Text = "Ngày bắt đầu:";
            // 
            // labelNgayTao
            // 
            this.labelNgayTao.AutoSize = true;
            this.labelNgayTao.Location = new System.Drawing.Point(46, 68);
            this.labelNgayTao.Margin = new System.Windows.Forms.Padding(35, 32, 0, 0);
            this.labelNgayTao.Name = "labelNgayTao";
            this.labelNgayTao.Size = new System.Drawing.Size(60, 14);
            this.labelNgayTao.TabIndex = 13;
            this.labelNgayTao.Text = "Ngày tạo:";
            // 
            // dateTimePickerNgayKetThuc
            // 
            this.dateTimePickerNgayKetThuc.Checked = false;
            this.dateTimePickerNgayKetThuc.Location = new System.Drawing.Point(115, 118);
            this.dateTimePickerNgayKetThuc.Name = "dateTimePickerNgayKetThuc";
            this.dateTimePickerNgayKetThuc.ShowCheckBox = true;
            this.dateTimePickerNgayKetThuc.Size = new System.Drawing.Size(233, 22);
            this.dateTimePickerNgayKetThuc.TabIndex = 12;
            this.dateTimePickerNgayKetThuc.ValueChanged += new System.EventHandler(this.dateTimePickerNgayKetThuc_ValueChanged);
            // 
            // dateTimePickerNgayBatDau
            // 
            this.dateTimePickerNgayBatDau.Checked = false;
            this.dateTimePickerNgayBatDau.Location = new System.Drawing.Point(115, 90);
            this.dateTimePickerNgayBatDau.Name = "dateTimePickerNgayBatDau";
            this.dateTimePickerNgayBatDau.ShowCheckBox = true;
            this.dateTimePickerNgayBatDau.Size = new System.Drawing.Size(233, 22);
            this.dateTimePickerNgayBatDau.TabIndex = 11;
            this.dateTimePickerNgayBatDau.ValueChanged += new System.EventHandler(this.dateTimePickerNgayBatDau_ValueChanged);
            // 
            // labelTrangThai
            // 
            this.labelTrangThai.AutoSize = true;
            this.labelTrangThai.Location = new System.Drawing.Point(40, 37);
            this.labelTrangThai.Margin = new System.Windows.Forms.Padding(35, 22, 0, 0);
            this.labelTrangThai.Name = "labelTrangThai";
            this.labelTrangThai.Size = new System.Drawing.Size(66, 14);
            this.labelTrangThai.TabIndex = 10;
            this.labelTrangThai.Text = "Trạng thái:";
            // 
            // dateTimePickerNgayTao
            // 
            this.dateTimePickerNgayTao.Checked = false;
            this.dateTimePickerNgayTao.Location = new System.Drawing.Point(115, 62);
            this.dateTimePickerNgayTao.Name = "dateTimePickerNgayTao";
            this.dateTimePickerNgayTao.ShowCheckBox = true;
            this.dateTimePickerNgayTao.Size = new System.Drawing.Size(233, 22);
            this.dateTimePickerNgayTao.TabIndex = 9;
            this.dateTimePickerNgayTao.Value = new System.DateTime(2025, 5, 11, 0, 17, 45, 0);
            this.dateTimePickerNgayTao.ValueChanged += new System.EventHandler(this.dateTimePickerNgayTao_ValueChanged);
            // 
            // comboBoxTrangThai
            // 
            this.comboBoxTrangThai.FormattingEnabled = true;
            this.comboBoxTrangThai.Location = new System.Drawing.Point(115, 34);
            this.comboBoxTrangThai.Margin = new System.Windows.Forms.Padding(0, 0, 30, 3);
            this.comboBoxTrangThai.Name = "comboBoxTrangThai";
            this.comboBoxTrangThai.Size = new System.Drawing.Size(233, 22);
            this.comboBoxTrangThai.TabIndex = 8;
            // 
            // BoLocDuAnControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.labelNgayKetThuc);
            this.Controls.Add(this.labelNgayBatDau);
            this.Controls.Add(this.labelNgayTao);
            this.Controls.Add(this.dateTimePickerNgayKetThuc);
            this.Controls.Add(this.dateTimePickerNgayBatDau);
            this.Controls.Add(this.labelTrangThai);
            this.Controls.Add(this.dateTimePickerNgayTao);
            this.Controls.Add(this.comboBoxTrangThai);
            this.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "BoLocDuAnControl";
            this.Size = new System.Drawing.Size(378, 208);
            this.Load += new System.EventHandler(this.BoLocDuAnControl_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelNgayKetThuc;
        private System.Windows.Forms.Label labelNgayBatDau;
        private System.Windows.Forms.Label labelNgayTao;
        private System.Windows.Forms.DateTimePicker dateTimePickerNgayKetThuc;
        private System.Windows.Forms.DateTimePicker dateTimePickerNgayBatDau;
        private System.Windows.Forms.Label labelTrangThai;
        private System.Windows.Forms.DateTimePicker dateTimePickerNgayTao;
        private System.Windows.Forms.ComboBox comboBoxTrangThai;
    }
}
