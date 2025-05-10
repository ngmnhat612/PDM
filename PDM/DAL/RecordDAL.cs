using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PDM.DTO;

namespace PDM.DAL
{
    public class RecordDAL
    {
        public static List<Record> GetAllRecords()
        {
            List<Record> list = new List<Record>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllRecords", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Record r = new Record
                    {
                        RecordCode = dr["RecordCode"].ToString(),
                        RecordName = dr["RecordName"].ToString(),
                        RecordTypeName = dr["RecordTypeName"]?.ToString(),
                        ProjectName = dr["ProjectName"]?.ToString(),
                        AuthorName = dr["AuthorName"]?.ToString(),
                        RecordStatus = dr["RecordStatus"].ToString(),
                        RecordCreationDate = (DateTime)dr["RecordCreationDate"],
                        RecordReleaseDate = dr["RecordReleaseDate"] as DateTime?,
                        RecordExpiryDate = dr["RecordExpiryDate"] as DateTime?,
                        RecordVersion = (int)dr["RecordVersion"],
                        RecordDescription = dr["RecordDescription"]?.ToString(),
                        RecordNote = dr["RecordNote"]?.ToString()
                    };
                    list.Add(r);
                }
            }

            return list;
        }
    }
}
