using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PDM.DTO;

namespace PDM.DAL
{
    public class SupplementDAL
    {
        public static List<SupplementDTO> GetAllContractors()
        {
            List<SupplementDTO> list = new List<SupplementDTO>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllContractorCode", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    SupplementDTO s = new SupplementDTO
                    {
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

        public static List<SupplementDTO> GetAllSubcontractors()
        {
            List<SupplementDTO> list = new List<SupplementDTO>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllSubcontractorCode", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    SupplementDTO s = new SupplementDTO
                    {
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

        public static List<SupplementDTO> GetAllVendors()
        {
            List<SupplementDTO> list = new List<SupplementDTO>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllVendorCode", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    SupplementDTO s = new SupplementDTO
                    {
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

        public static List<SupplementDTO> GetAllDestinations()
        {
            List<SupplementDTO> list = new List<SupplementDTO>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllDestinationCode", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    SupplementDTO s = new SupplementDTO
                    {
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

        public static List<SupplementDTO> GetAllFacilities()
        {
            List<SupplementDTO> list = new List<SupplementDTO>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllFacilityCode", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    SupplementDTO s = new SupplementDTO
                    {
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


        public static List<SupplementDTO> GetAllFWBS()
        {
            List<SupplementDTO> list = new List<SupplementDTO>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllFWBSCode", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    SupplementDTO s = new SupplementDTO
                    {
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
