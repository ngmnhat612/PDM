using System;

namespace PDM.DTO
{
    public class DocumentType
    {
        public int DocumentTypeID { get; set; }
        public int ApprovalWorkflowID { get; set; }
        public string DocumentTypeCode { get; set; }
        public string DocumentTypeName { get; set; }
        public string DocumentTypeDescription { get; set; }
    }
}