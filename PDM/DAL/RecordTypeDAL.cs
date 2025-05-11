using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PDM.DTO;

namespace PDM.DAL
{
    public class RecordTypeDAL
    {
        public static List<RecordType> GetAllRecordTypes()
        {
            List<RecordType> list = new List<RecordType>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllRecordTypes", con)) // Tên stored procedure bạn cần tạo
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    RecordType rt = new RecordType
                    {
                        RecordTypeID = (int)dr["RecordTypeID"],
                        RecordTypeCode = dr["RecordTypeCode"].ToString(),
                        RecordTypeName = dr["RecordTypeName"].ToString(),
                        RecordTypeStatus = dr["RecordTypeStatus"].ToString(),
                        ApprovalWorkflowName = dr["ApprovalWorkflowName"]?.ToString(),
                        RecordTypeDescription = dr["RecordTypeDescription"]?.ToString()
                    };
                    list.Add(rt);
                }
            }

            return list;
        }

        public static List<string> GetAllRecordTypeNames()
        {
            List<string> list = new List<string>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllRecordTypeNames", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(dr["RecordTypeName"].ToString());
                }
            }

            return list;
        }

    }
}
