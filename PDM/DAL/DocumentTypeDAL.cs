using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PDM.DTO;

namespace PDM.DAL
{
    public class DocumentTypeDAL
    {
        public static List<DocumentType> GetAllDocumentTypes()
        {
            List<DocumentType> documentTypes = new List<DocumentType>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllDocumentTypes", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    documentTypes.Add(new DocumentType
                    {
                        DocumentTypeID = (int)dr["DocumentTypeID"],
                        DocumentTypeCode = dr["DocumentTypeCode"].ToString(),
                        DocumentTypeName = dr["DocumentTypeName"].ToString(),
                        DocumentTypeStatus = dr["DocumentTypeStatus"].ToString(),
                        DocumentTypeDescription = dr["DocumentTypeDescription"]?.ToString(),
                        ApprovalWorkflowName = dr["ApprovalWorkflowName"]?.ToString(),
                    });
                }
            }

            return documentTypes;
        }
    }
}
