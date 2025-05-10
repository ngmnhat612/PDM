using System.Configuration;
using System.Data.SqlClient;

namespace PDM.DAL 
{
    public class Database
    {
        private static string conStr = ConfigurationManager.ConnectionStrings["conStr"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(conStr);
        }
    }
}