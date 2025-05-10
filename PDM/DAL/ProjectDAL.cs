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
    }
}
