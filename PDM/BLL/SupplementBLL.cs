using System.Collections.Generic;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class SupplementBLL
    {
        public static List<SupplementDTO> GetAllContractors()
        {
            return SupplementDAL.GetAllContractors();
        }

        public static List<SupplementDTO> GetAllSubcontractors()
        {
            return SupplementDAL.GetAllSubcontractors();
        }

        public static List<SupplementDTO> GetAllVendors()
        {
            return SupplementDAL.GetAllVendors();
        }

        public static List<SupplementDTO> GetAllDestinations()
        {
            return SupplementDAL.GetAllDestinations();
        }

        public static List<SupplementDTO> GetAllFacilities()
        {
            return SupplementDAL.GetAllFacilities();
        }


        public static List<SupplementDTO> GetAllFWBS()
        {
            return SupplementDAL.GetAllFWBS();
        }
    }
}
