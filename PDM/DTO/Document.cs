using System;

namespace PDM.DTO
{
    public class DocumentDataGridViewDTO
    {
        public string DocumentCode { get; set; }
        public string DocumentName { get; set; }
        public string RecordNames { get; set; }
        public string UploaderName { get; set; }
        public string DocumentStatus { get; set; }
        public DateTime DocumentUploadDate { get; set; }
        public DateTime? DocumentReleaseDate { get; set; }
        public DateTime? DocumentExpiryDate { get; set; }
        public string DocumentRevision { get; set; }
        public string DocumentFileExtension { get; set; }
        public string DocumentDescription { get; set; }
        public string DocumentNote { get; set; }
    }
}
