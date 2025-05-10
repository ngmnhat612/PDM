using System;

namespace PDM.DTO
{
    public class Supplement
    {
        public int SupplementID { get; set; }
        public int SupplementTypeID { get; set; }
        public string SupplementCode { get; set; }
        public string SupplementName { get; set; }
        public string SupplementStatus { get; set; }
        public string SupplementDescription { get; set; }
    }
}