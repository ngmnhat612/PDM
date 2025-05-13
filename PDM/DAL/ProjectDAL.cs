using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PDM.DTO;

namespace PDM.DAL
{
    public class ProjectDAL
    {
        public static List<Project> GetAllProjects()
        {
            List<Project> projects = new List<Project>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetAllProjects", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    projects.Add(new Project
                    {
                        ProjectID = (int)dr["ProjectID"],
                        UserID = (int)dr["UserID"],
                        ManagerName = dr["ManagerName"]?.ToString(),
                        ProjectCode = dr["ProjectCode"].ToString(),
                        ProjectName = dr["ProjectName"].ToString(),
                        ProjectStatus = dr["ProjectStatus"].ToString(),
                        ProjectCreationDate = (DateTime)dr["ProjectCreationDate"],
                        ProjectStartDate = dr["ProjectStartDate"] as DateTime?,
                        ProjectEndDate = dr["ProjectEndDate"] as DateTime?,
                        ProjectDescription = dr["ProjectDescription"]?.ToString(),
                        ProjectNote = dr["ProjectNote"]?.ToString()
                    });
                }
            }

            return projects;
        }
        // Thêm dự án mới
        public static bool AddProject(int userID, string projectCode, string projectName, string projectStatus, DateTime projectCreationDate, DateTime? projectStartDate, DateTime? projectEndDate, string projectDesc, string projectNote)
        {
            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_AddProject", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@ProjectCode", projectCode);
                cmd.Parameters.AddWithValue("@ProjectName", projectName);
                cmd.Parameters.AddWithValue("@ProjectStatus", projectStatus);
                cmd.Parameters.AddWithValue("@ProjectCreationDate", projectCreationDate);
                cmd.Parameters.AddWithValue("@ProjectStartDate", (object)projectStartDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProjectEndDate", (object)projectEndDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProjectDescription", (object)projectDesc ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProjectNote", (object)projectNote ?? DBNull.Value);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
