using System;

namespace PDM.DTO
{
    public class Project
    {
        public int ProjectID { get; set; }
        public int UserID { get; set; }
        public string ManagerName { get; set; }
        public string ProjectCode { get; set; }
        public string ProjectName { get; set; }
        public string ProjectStatus { get; set; }
        public DateTime ProjectCreationDate { get; set; }
        public DateTime? ProjectStartDate { get; set; }
        public DateTime? ProjectEndDate { get; set; }
        public string ProjectDescription { get; set; }
        public string ProjectNote { get; set; }
    }
}