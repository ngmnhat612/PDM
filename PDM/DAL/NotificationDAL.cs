using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PDM.DTO;

namespace PDM.DAL
{
    public class NotificationDAL
    {
        public static List<Notification> GetNotificationsByUserID(int userID)
        {
            List<Notification> list = new List<Notification>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetNotificationsByUserID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Notification n = new Notification
                    {
                        NotificationID = (int)dr["NotificationID"],
                        NotificationTypeID = (int)dr["NotificationTypeID"],
                        RecordID = dr["RecordID"] as int?,
                        DocumentID = dr["DocumentID"] as int?,
                        NotificationSubject = dr["NotificationSubject"].ToString(),
                        NotificationBody = dr["NotificationBody"]?.ToString(),
                        NotificationStatus = dr["NotificationStatus"].ToString(),
                        NotificationTimestamp = (DateTime)dr["NotificationTimestamp"]
                    };
                    list.Add(n);
                }
            }

            return list;
        }

        public static List<Notification> GetUnreadNotificationsByUserID(int userID)
        {
            List<Notification> list = new List<Notification>();

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetUnreadNotificationsByUserID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Notification n = new Notification
                    {
                        NotificationID = (int)dr["NotificationID"],
                        NotificationTypeID = (int)dr["NotificationTypeID"],
                        RecordID = dr["RecordID"] as int?,
                        DocumentID = dr["DocumentID"] as int?,
                        NotificationSubject = dr["NotificationSubject"].ToString(),
                        NotificationBody = dr["NotificationBody"]?.ToString(),
                        NotificationStatus = dr["NotificationStatus"].ToString(),
                        NotificationTimestamp = (DateTime)dr["NotificationTimestamp"]
                    };
                    list.Add(n);
                }
            }

            return list;
        }

        public static void MarkNotificationAsRead(int notificationID, int userID)
        {
            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_MarkNotificationAsRead", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NotificationID", notificationID);
                cmd.Parameters.AddWithValue("@UserID", userID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void CheckAndSendExpiryWarnings()
        {
            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_SendExpiryWarnings", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
