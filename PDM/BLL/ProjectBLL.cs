using System;
using System.Collections.Generic;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class ProjectBLL
    {
        public static List<Project> GetAllProjects()
        {
            return ProjectDAL.GetAllProjects();
        }
        // Thêm dự án mới
        public static bool AddProject(int userID, string projectCode, string projectName, string projectStatus, DateTime projectCreationDate, DateTime projectStartDate, DateTime projectEndDate, string projectDesc, string projectNote)
        {
            return ProjectDAL.AddProject(userID, projectCode, projectName, projectStatus, projectCreationDate, projectStartDate, projectEndDate, projectDesc, projectNote);
        }
    }
}
