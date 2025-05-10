using System;

namespace PDM.DTO
{
    public class RecordType
    {
        public int RecordTypeID { get; set; }
        public int ApprovalWorkflowID { get; set; }
        public string RecordTypeCode { get; set; }
        public string RecordTypeName { get; set; }
        public string RecordTypeDescription { get; set; }
    }
}