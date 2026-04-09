using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PDM.DTO;

namespace PDM.DAL
{
    public class SupplementDAL
    {
        public static List<Supplement> GetAllContractors()
        {
            return GetSupplementsByStoredProc("sp_GetAllContractors");
        }

        public static List<Supplement> GetAllSubcontractors()
        {
            return GetSupplementsByStoredProc("sp_GetAllSubcontractors");
        }

        public static List<Supplement> GetAllVendors()
        {
            return GetSupplementsByStoredProc("sp_GetAllVendors");
        }

        public static List<Supplement> GetAllDestinations()
        {
            return GetSupplementsByStoredProc("sp_GetAllDestinations");
        }

        public static List<Supplement> GetAllFacilities()
        {
            return GetSupplementsByStoredProc("sp_GetAllFacilities");
        }

        public static List<Supplement> GetAllFWBS()
        {
            return GetSupplementsByStoredProc("sp_GetAllFWBS");
        }

        private static List<Supplement> GetSupplementsByStoredProc(string storedProcName)
        {
            List<Supplement> list = new List<Supplement>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand(storedProcName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Supplement s = new Supplement
                    {
                        SupplementID = (int)dr["SupplementID"],
                        SupplementCode = dr["SupplementCode"].ToString(),
                        SupplementName = dr["SupplementName"]?.ToString(),
                        SupplementStatus = dr["SupplementStatus"]?.ToString(),
                        SupplementDescription = dr["SupplementDescription"]?.ToString()
                    };
                    list.Add(s);
                }
            }

            return list;
        }
    }
}