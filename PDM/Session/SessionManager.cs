using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using PDM.DAL;

namespace PDM.Session
{
    public static class SessionManager
    {
        public static int SessionID { get; private set; }

        public static void CreateSession(int userId)
        {
            string ipAddress = GetIPAddress();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_CreateUserSession", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@IPAddress", ipAddress);

                con.Open();
                SessionID = Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void EndSession()
        {
            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_CloseUserSession", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SessionID", SessionID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static string GetIPAddress()
        {
            string hostName = Dns.GetHostName();
            var ipEntry = Dns.GetHostEntry(hostName);
            foreach (var ip in ipEntry.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return "Unknown";
        }
    }
}
