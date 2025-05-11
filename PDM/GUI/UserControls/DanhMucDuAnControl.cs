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
using PDM.DAL;
using PDM.DTO;

namespace PDM
{
    public partial class DanhMucDuAnControl : UserControl
    {
        // Khai báo biến thành viên
        private List<Project> originalProjects = new List<Project>();

        public DanhMucDuAnControl()
        {
            InitializeComponent();
        }
        // CONTROLLOAD
        private void DanhMucDuAnControl_Load(object sender, EventArgs e)
        {
            LoadProjects();
        }

        // Phương thức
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

        public void LoadProjects()
        {
            originalProjects = ProjectBLL.GetAllProjects();
            DisplayProjects(originalProjects);
        }

        private void DisplayProjects(List<Project> projects)
        {
            dataGridViewDanhSachDuAn.Rows.Clear();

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

        public void SearchProjects(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                DisplayProjects(originalProjects);
                return;
            }

            keyword = keyword.Trim().ToLower();
            var filtered = originalProjects.FindAll(p =>
                (p.ProjectCode != null && p.ProjectCode.ToLower().Contains(keyword)) ||
                (p.ProjectName != null && p.ProjectName.ToLower().Contains(keyword)) ||
                (p.ManagerName != null && p.ManagerName.ToLower().Contains(keyword))
            );

            DisplayProjects(filtered);
        }
        public void FilterProjects(string status, DateTime? startDate = null)
        {
            var filtered = originalProjects.FindAll(p =>
                (string.IsNullOrEmpty(status) || p.ProjectStatus == status) &&
                (!startDate.HasValue || (p.ProjectStartDate.HasValue && p.ProjectStartDate.Value.Date == startDate.Value.Date))
            );

            DisplayProjects(filtered);
        }

    }
}
