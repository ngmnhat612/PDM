using System.Collections.Generic;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class ProjectPhaseBLL
    {
        public static int GetProjectPhaseIDByName(string phaseName)
        {
            return ProjectPhaseDAL.GetProjectPhaseIDByName(phaseName);
        }
    }
}
