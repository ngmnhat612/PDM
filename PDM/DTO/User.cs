using System;

namespace PDM.DTO
{
    public class User
    {
        public int UserID { get; set; }
        public int UserTypeID { get; set; }
        public int? DepartmentID { get; set; }
        public int? PositionID { get; set; }
        public string UserEmail { get; set; }
        public string UserName { get; set; }
        public string UserPassword { get; set; }
        public string UserStatus { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}