using System;

namespace PDM.DTO
{
    public class UserEmail
    {
        public int EmailID { get; set; }
        public int SenderID { get; set; }
        public int ReceiverID { get; set; }
        public bool IsRead { get; set; }
    }
}