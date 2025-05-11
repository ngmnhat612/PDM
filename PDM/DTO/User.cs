using System;

public class UserDTO
{
    public int UserID { get; set; }
    public string UserName { get; set; }
    public string UserEmail { get; set; }
    public string UserStatus { get; set; }
    public int? DepartmentID { get; set; }
    public string DepartmentName { get; set; }
    public int? PositionID { get; set; }
    public string PositionName { get; set; }
    public string UserTypeName { get; set; }
    public string UserTypeCode { get; set; }
    public string UserPassword { get; set; }
    public DateTime? ExpiryDate { get; set; }

}
