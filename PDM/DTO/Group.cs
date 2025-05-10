using System;

namespace PDM.DTO
{
    public class Group
    {
        public int GroupID { get; set; }
        public string GroupEmail { get; set; }
        public string GroupName { get; set; }
        public DateTime GroupCreationDate { get; set; }
    }
}