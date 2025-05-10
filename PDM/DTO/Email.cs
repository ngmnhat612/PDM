using System;

namespace PDM.DTO
{
    public class Email
    {
        public int EmailID { get; set; }
        public int ProjectID { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
        public DateTime EmailTimestamp { get; set; }
    }
}