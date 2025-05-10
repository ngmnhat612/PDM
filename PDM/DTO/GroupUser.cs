using System;

namespace PDM.DTO
{
    public class GroupUser
    {
        public int GroupID { get; set; }
        public int UserID { get; set; }
        public string UserRole { get; set; }
        public DateTime AssignmentDate { get; set; }
    }
}