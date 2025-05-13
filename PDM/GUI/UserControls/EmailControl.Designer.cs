namespace PDM
{
    partial class EmailControl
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
            this.textBoxDen = new System.Windows.Forms.TextBox();
            this.textBoxTieuDe = new System.Windows.Forms.TextBox();
            this.richTextBoxNoiDung = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxDen
            // 
            this.textBoxDen.Location = new System.Drawing.Point(91, 69);
            this.textBoxDen.Name = "textBoxDen";
            this.textBoxDen.Size = new System.Drawing.Size(601, 20);
            this.textBoxDen.TabIndex = 0;
            // 
            // textBoxTieuDe
            // 
            this.textBoxTieuDe.Location = new System.Drawing.Point(91, 138);
            this.textBoxTieuDe.Name = "textBoxTieuDe";
            this.textBoxTieuDe.Size = new System.Drawing.Size(601, 20);
            this.textBoxTieuDe.TabIndex = 1;
            // 
            // richTextBoxNoiDung
            // 
            this.richTextBoxNoiDung.Location = new System.Drawing.Point(91, 223);
            this.richTextBoxNoiDung.Name = "richTextBoxNoiDung";
            this.richTextBoxNoiDung.Size = new System.Drawing.Size(601, 96);
            this.richTextBoxNoiDung.TabIndex = 2;
            this.richTextBoxNoiDung.Text = "";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(239, 385);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(142, 62);
            this.button1.TabIndex = 3;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(417, 385);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(142, 62);
            this.button2.TabIndex = 4;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // EmailControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.richTextBoxNoiDung);
            this.Controls.Add(this.textBoxTieuDe);
            this.Controls.Add(this.textBoxDen);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "EmailControl";
            this.Size = new System.Drawing.Size(759, 506);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxDen;
        private System.Windows.Forms.TextBox textBoxTieuDe;
        private System.Windows.Forms.RichTextBox richTextBoxNoiDung;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}
