using System;

namespace PDM.DTO
{
    public class DocumentType
    {
        public int DocumentTypeID { get; set; }
        public string DocumentTypeCode { get; set; }
        public string DocumentTypeName { get; set; }
        public string DocumentTypeStatus { get; set; }
        public string ApprovalWorkflowName { get; set; }
        public string DocumentTypeDescription { get; set; }
    }
}