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
        // Thêm hồ sơ mới
        public static bool AddRecord(int userID, string recordCode, string recordName, int recordTypeID, int projectID, string recordStatus, DateTime recordCreationDate, DateTime recordReleaseDate, DateTime recordExpiryDate, int recordVersion, string recordDescription, string recordNote)
        {
            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_AddRecord", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@RecordCode", recordCode);
                cmd.Parameters.AddWithValue("@RecordName", recordName);
                cmd.Parameters.AddWithValue("@RecordTypeID", recordTypeID);
                cmd.Parameters.AddWithValue("@ProjectID", projectID);
                cmd.Parameters.AddWithValue("@RecordStatus", recordStatus);
                cmd.Parameters.AddWithValue("@RecordCreationDate", recordCreationDate);
                cmd.Parameters.AddWithValue("@RecordReleaseDate", (object)recordReleaseDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RecordExpiryDate", (object)recordExpiryDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RecordVersion", recordVersion);
                cmd.Parameters.AddWithValue("@RecordDescription", (object)recordDescription ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RecordNote", (object)recordNote ?? DBNull.Value);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
