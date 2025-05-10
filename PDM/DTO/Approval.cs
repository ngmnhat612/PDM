using System;

namespace PDM.DTO
{
    public class Approval
    {
        public int ApprovalID { get; set; }
        public int UserID { get; set; }
        public int? RecordID { get; set; }
        public int? DocumentID { get; set; }
        public int ApprovalLevel { get; set; }
        public string ApprovalComment { get; set; }
        public string ApprovalStatus { get; set; }
        public DateTime ApprovalDate { get; set; }
    }
}