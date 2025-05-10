using System;

namespace PDM.DTO
{
    public class Notification
    {
        public int NotificationID { get; set; }
        public int NotificationTypeID { get; set; }
        public int? RecordID { get; set; }
        public int? DocumentID { get; set; }
        public string NotificationSubject { get; set; }
        public string NotificationBody { get; set; }
        public string NotificationStatus { get; set; }
        public DateTime NotificationTimestamp { get; set; }
    }
}