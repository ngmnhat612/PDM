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
    public partial class ThietLapMaControl : UserControl
    {
        public ThietLapMaControl()
        {
            InitializeComponent();
        }

        // CONTROLLOAD
        private void ThietLapMaControl_Load(object sender, EventArgs e)
        {
            ColumnLuongPheDuyet.Items.AddRange("Phê duyệt Hồ sơ");
            ColumnLuongPheDuyet.Items.AddRange("Phê duyệt Hồ sơ");
            ColumnLuongPheDuyet.Items.AddRange("Phê duyệt Hồ sơ");
            ColumnLuongPheDuyet.Items.AddRange("Phê duyệt Hồ sơ");
            ColumnLuongPheDuyet.Items.AddRange("Phê duyệt Hồ sơ");
            ColumnLuongPheDuyet.Items.AddRange("Phê duyệt Hồ sơ");
            ColumnLuongPheDuyet.Items.AddRange("Phê duyệt Hồ sơ");
            LoadRecordTypesToDataGridView();
            LoadContractorToDataGridView();
            LoadSubcontractorToDataGridView();
            LoadVendorToDataGridView();
            LoadDestinationToDataGridView();
            LoadFacilityToDataGridView();
            LoadFWBSToDataGridView();

        }

        // Phương thức
        private void LoadRecordTypesToDataGridView()
        {
            dataGridViewMaLoaiHoSo.Rows.Clear();
            var recordTypes = RecordTypeBLL.GetAllRecordTypes();

            foreach (var rt in recordTypes)
            {
                dataGridViewMaLoaiHoSo.Rows.Add(
                    rt.RecordTypeCode,
                    rt.RecordTypeName,
                    rt.RecordTypeStatus,
                    rt.ApprovalWorkflowName,
                    rt.RecordTypeDescription
                );
            }
        }
        private void LoadContractorToDataGridView()
        {
            dataGridViewMaNhaThau.Rows.Clear();
            var contractors = SupplementBLL.GetAllContractors(); 

            foreach (var contractor in contractors)
            {
                dataGridViewMaNhaThau.Rows.Add(
                    contractor.SupplementCode,
                    contractor.SupplementName,
                    contractor.SupplementStatus,
                    contractor.SupplementDescription
                );
            }
        }

        private void LoadSubcontractorToDataGridView()
        {
            dataGridViewMaNhaThauPhu.Rows.Clear();
            var subcontractors = SupplementBLL.GetAllSubcontractors();

            foreach (var sub in subcontractors)
            {
                dataGridViewMaNhaThauPhu.Rows.Add(
                    sub.SupplementCode,
                    sub.SupplementName,
                    sub.SupplementStatus,
                    sub.SupplementDescription
                );
            }
        }


        private void LoadVendorToDataGridView()
        {
            dataGridViewMaNhaCungCap.Rows.Clear();
            var vendors = SupplementBLL.GetAllVendors();

            foreach (var vendor in vendors)
            {
                dataGridViewMaNhaCungCap.Rows.Add(
                    vendor.SupplementCode,
                    vendor.SupplementName,
                    vendor.SupplementStatus,
                    vendor.SupplementDescription
                );
            }
        }

        private void LoadDestinationToDataGridView()
        {
            dataGridViewMaDiaDiem.Rows.Clear();
            var destinations = SupplementBLL.GetAllDestinations();

            foreach (var dest in destinations)
            {
                dataGridViewMaDiaDiem.Rows.Add(
                    dest.SupplementCode,
                    dest.SupplementName,
                    dest.SupplementStatus,
                    dest.SupplementDescription
                );
            }
        }

        private void LoadFacilityToDataGridView()
        {
            dataGridViewMaCoSo.Rows.Clear();
            var facilities = SupplementBLL.GetAllFacilities();

            foreach (var f in facilities)
            {
                dataGridViewMaCoSo.Rows.Add(
                    f.SupplementCode,
                    f.SupplementName,
                    f.SupplementStatus,
                    f.SupplementDescription
                );
            }
        }

        private void LoadFWBSToDataGridView()
        {
            dataGridViewMaFWBS.Rows.Clear();
            var fwbsList = SupplementBLL.GetAllFWBS();

            foreach (var fwbs in fwbsList)
            {
                dataGridViewMaFWBS.Rows.Add(
                    fwbs.SupplementCode,
                    fwbs.SupplementName,
                    fwbs.SupplementStatus,
                    fwbs.SupplementDescription
                );
            }
        }


    }
}
