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
    public partial class DanhMucDuAnControl : UserControl
    {
        public DanhMucDuAnControl()
        {
            InitializeComponent();
        }
        // CONTROLLOAD
        private void DanhMucDuAnControl_Load(object sender, EventArgs e)
        {
            LoadProjectsToDataGridView();
        }

        public void SelectTabPageByName(string tabName)
        {
            foreach (TabPage tab in tabControlDanhMucDuAn.TabPages)
            {
                if (tab.Name == tabName)
                {
                    tabControlDanhMucDuAn.SelectedTab = tab;
                    break;
                }
            }
        }

        // Phương thức
        private void LoadProjectsToDataGridView()
        {
            dataGridViewDanhSachDuAn.Rows.Clear();
            var projects = ProjectBLL.GetAllProjects();

            foreach (var p in projects)
            {
                dataGridViewDanhSachDuAn.Rows.Add(
                    p.ProjectCode,
                    p.ProjectName,
                    p.ManagerName,
                    p.ProjectStatus,
                    p.ProjectCreationDate.ToString("dd/MM/yyyy"),
                    p.ProjectStartDate?.ToString("dd/MM/yyyy"),
                    p.ProjectEndDate?.ToString("dd/MM/yyyy"),
                    p.ProjectDescription,
                    p.ProjectNote
                );
            }
        }

        
    }
}
