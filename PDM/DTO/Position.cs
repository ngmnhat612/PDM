using System;

namespace PDM.DTO
{
    public class Position
    {
        public int PositionID { get; set; }
        public int PermissionID { get; set; }
        public string PositionCode { get; set; }
        public string PositionName { get; set; }
        public string PositionDescription { get; set; }
        public int ApprovalLevel { get; set; }
    }
}