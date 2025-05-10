using System;

namespace PDM.DTO
{
    public class Record
    {
        public string RecordCode { get; set; }
        public string RecordName { get; set; }
        public string RecordTypeName { get; set; }
        public string ProjectName { get; set; }
        public string AuthorName { get; set; }
        public string RecordStatus { get; set; }
        public DateTime RecordCreationDate { get; set; }
        public DateTime? RecordReleaseDate { get; set; }
        public DateTime? RecordExpiryDate { get; set; }
        public int RecordVersion { get; set; }
        public string RecordDescription { get; set; }
        public string RecordNote { get; set; }
    }
}
