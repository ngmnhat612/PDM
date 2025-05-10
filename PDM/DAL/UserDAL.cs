using System;
using System.Data;
using System.Data.SqlClient;
using PDM.DTO;

namespace PDM.DAL
{
    public class UserDAL
    {
        public static User GetUserByEmailAndPassword(string email, string hashedPassword)
        {
            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetUserByEmailAndPassword", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", hashedPassword);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new User
                    {
                        UserID = (int)dr["UserID"],
                        UserTypeID = (int)dr["UserTypeID"],
                        DepartmentID = dr["DepartmentID"] as int?,
                        PositionID = dr["PositionID"] as int?,
                        UserEmail = dr["UserEmail"].ToString(),
                        UserName = dr["UserName"].ToString(),
                        UserPassword = dr["UserPassword"].ToString(),
                        UserStatus = dr["UserStatus"].ToString(),
                        ExpiryDate = dr["ExpiryDate"] as DateTime?
                    };
                }
            }

            return null;
        }

        /// <summary>
        /// Lấy hồ sơ người dùng theo UserID
        /// </summary>
        public static UserProfile GetUserProfile(int userID)
        {
            UserProfile profile = null;

            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetUserProfile", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    profile = new UserProfile
                    {
                        UserName = dr["UserName"].ToString(),
                        UserEmail = dr["UserEmail"].ToString(),
                        PositionName = dr["PositionName"] != DBNull.Value ? dr["PositionName"].ToString() : null,
                        DepartmentName = dr["DepartmentName"] != DBNull.Value ? dr["DepartmentName"].ToString() : null,
                        PermissionName = dr["PermissionName"] != DBNull.Value ? dr["PermissionName"].ToString() : null,
                        UserTypeName = dr["UserTypeName"] != DBNull.Value ? dr["UserTypeName"].ToString() : null
                    };
                }
            }

            return profile;
        }
        /// <summary>
        /// Cập nhật tên người dùng
        /// </summary>
        public static bool UpdateUserName(int userID, string newUserName)
        {
            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_UpdateUserInfo", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@UserName", newUserName);
                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}
