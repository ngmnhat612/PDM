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
    }
}
