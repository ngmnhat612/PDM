namespace PDM.Session
{
    public static class CurrentUser
    {
        public static int UserID { get; set; }
        public static string UserName { get; set; }
        public static string UserEmail { get; set; }

        public static int UserTypeID { get; set; }
        public static int? DepartmentID { get; set; }
        public static int? PositionID { get; set; }

        public static void Clear()
        {
            UserID = 0;
            UserName = null;
            UserEmail = null;
            UserTypeID = 0;
            DepartmentID = null;
            PositionID = null;
        }
    }
}
