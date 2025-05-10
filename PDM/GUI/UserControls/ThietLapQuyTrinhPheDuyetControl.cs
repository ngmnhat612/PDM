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
            ColumnLuongPheDuyet.Items.AddRange("Đang hoạt động", "Ngừng hoạt động");
            LoadRecordTypesToDataGridView();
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
                    rt.ApprovalWorkflowName,
                    rt.RecordTypeStatus,
                    rt.RecordTypeDescription
                );
            }
        }


    }
}
