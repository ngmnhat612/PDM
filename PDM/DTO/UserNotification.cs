using System;

namespace PDM.DTO
{
    public class UserNotification
    {
        public int NotificationID { get; set; }
        public int UserID { get; set; }
        public bool IsRead { get; set; }
    }
}