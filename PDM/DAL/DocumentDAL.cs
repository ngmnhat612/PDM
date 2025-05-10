using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PDM.DTO;

namespace PDM.DAL
{
    public class DocumentDAL
    {
        public static List<DocumentDataGridViewDTO> GetAllDocuments()
        {
            List<DocumentDataGridViewDTO> list = new List<DocumentDataGridViewDTO>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllDocuments", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DocumentDataGridViewDTO d = new DocumentDataGridViewDTO
                    {
                        DocumentCode = dr["DocumentCode"]?.ToString(),
                        DocumentName = dr["DocumentName"]?.ToString(),
                        RecordNames = dr["RecordNames"]?.ToString(),
                        UploaderName = dr["UploaderName"]?.ToString(),
                        DocumentStatus = dr["DocumentStatus"]?.ToString(),
                        DocumentUploadDate = (DateTime)dr["DocumentUploadDate"],
                        DocumentReleaseDate = dr["DocumentReleaseDate"] as DateTime?,
                        DocumentExpiryDate = dr["DocumentExpiryDate"] as DateTime?,
                        DocumentRevision = dr["DocumentRevision"]?.ToString(),
                        DocumentFileExtension = dr["DocumentFileExtension"]?.ToString(),
                        DocumentDescription = dr["DocumentDescription"]?.ToString(),
                        DocumentNote = dr["DocumentNote"]?.ToString()
                    };
                    list.Add(d);
                }
            }

            return list;
        }
    }
}
