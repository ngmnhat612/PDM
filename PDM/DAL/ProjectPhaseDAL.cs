using System;
using System.Data;
using System.Data.SqlClient;

namespace PDM.DAL
{
    public class ProjectPhaseDAL
    {
        public static int GetProjectPhaseIDByName(string phaseName)
        {
            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetProjectPhaseIDByName", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectPhaseName", phaseName);

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int id))
                    return id;

                return -1;
            }
        }
    }
}
