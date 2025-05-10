using System;

namespace PDM.DTO
{
    public class SupplementType
    {
        public int SupplementTypeID { get; set; }
        public int? SupplementTypeParentID { get; set; }
        public string SupplementTypeCode { get; set; }
        public string SupplementTypeName { get; set; }
        public string SupplementTypeDescription { get; set; }
    }
}