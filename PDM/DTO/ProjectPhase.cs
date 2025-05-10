using System;

namespace PDM.DTO
{
    public class ProjectPhase
    {
        public int ProjectPhaseID { get; set; }
        public int ProjectID { get; set; }
        public string ProjectPhaseName { get; set; }
        public DateTime? ProjectPhaseStartDate { get; set; }
        public DateTime? ProjectPhaseEndDate { get; set; }
        public string ProjectPhaseDescription { get; set; }
    }
}