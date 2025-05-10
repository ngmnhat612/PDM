using System;

namespace PDM.DTO
{
    public class Office
    {
        public int OfficeID { get; set; }
        public int OfficeTypeID { get; set; }
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public string OfficeDescription { get; set; }
    }
}