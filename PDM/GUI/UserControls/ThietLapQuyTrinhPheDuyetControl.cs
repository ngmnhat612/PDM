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

namespace PDM
{
    public partial class ThietLapQuyTrinhPheDuyetControl : UserControl
    {
        public ThietLapQuyTrinhPheDuyetControl()
        {
            InitializeComponent();
        }

        // CONTROLLOAD
        private void ThietLapQuyTrinhPheDuyetControl_Load(object sender, EventArgs e)
        {
            ColumnLuongPheDuyet.Items.AddRange("Phê duyệt Hồ sơ");
            ColumnLuongPheDuyet1.Items.AddRange("Phê duyệt Tài liệu");
            LoadRecordTypesToDataGridView();
            LoadDocumentTypesToDataGridView();
        }

        // Phương thức
        private void LoadRecordTypesToDataGridView()
        {
            dataGridViewLoaiHoSo.Rows.Clear();
            var recordTypes = RecordTypeBLL.GetAllRecordTypes();

            foreach (var rt in recordTypes)
            {
                dataGridViewLoaiHoSo.Rows.Add(
                    rt.RecordTypeCode,
                    rt.RecordTypeName,
                    rt.RecordTypeStatus,
                    rt.ApprovalWorkflowName,
                    rt.RecordTypeDescription
                );
            }
        }
        private void LoadDocumentTypesToDataGridView()
        {
            dataGridViewLoaiTaiLieu.Rows.Clear();
            var documentTypes = DocumentTypeBLL.GetAllDocumentTypes();

            foreach (var dt in documentTypes)
            {
                dataGridViewLoaiTaiLieu.Rows.Add(
                    dt.DocumentTypeCode,
                    dt.DocumentTypeName,
                    dt.DocumentTypeStatus,
                    dt.ApprovalWorkflowName,
                    dt.DocumentTypeDescription
                );
            }
        }



    }
}
