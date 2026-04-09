using System;

namespace PDM.DTO
{
    public class Project_ProjectPhase
    {
        public int ProjectID { get; set; }
        public int ProjectPhaseID { get; set; }
        public string ProjectPhaseName { get; set; }
        public string ProjectPhaseStatus { get; set; }
        public DateTime? ProjectPhaseStartDate { get; set; }
        public DateTime? ProjectPhaseEndDate { get; set; }
    }
}