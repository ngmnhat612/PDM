using System.Collections.Generic;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class SupplementBLL
    {
        public static List<Supplement> GetAllContractors()
        {
            return SupplementDAL.GetAllContractors();
        }

        public static List<Supplement> GetAllSubcontractors()
        {
            return SupplementDAL.GetAllSubcontractors();
        }

        public static List<Supplement> GetAllVendors()
        {
            return SupplementDAL.GetAllVendors();
        }

        public static List<Supplement> GetAllDestinations()
        {
            return SupplementDAL.GetAllDestinations();
        }

        public static List<Supplement> GetAllFacilities()
        {
            return SupplementDAL.GetAllFacilities();
        }


        public static List<Supplement> GetAllFWBS()
        {
            return SupplementDAL.GetAllFWBS();
        }
    }
}