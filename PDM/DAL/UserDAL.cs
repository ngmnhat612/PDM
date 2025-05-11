using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PDM.DTO;

namespace PDM.DAL
{
    public class UserDAL
    {
        public static UserDTO GetUserByEmailAndPassword(string email, string hashedPassword)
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
                    return new UserDTO
                    {
                        UserID = Convert.ToInt32(dr["UserID"]),
                        UserName = dr["UserName"].ToString(),
                        UserEmail = dr["UserEmail"].ToString(),
                        UserPassword = dr["UserPassword"].ToString(),
                        UserStatus = dr["UserStatus"].ToString(),
                        DepartmentID = dr["DepartmentID"] != DBNull.Value ? Convert.ToInt32(dr["DepartmentID"]) : (int?)null,
                        PositionID = dr["PositionID"] != DBNull.Value ? Convert.ToInt32(dr["PositionID"]) : (int?)null,
                        ExpiryDate = dr["ExpiryDate"] != DBNull.Value ? Convert.ToDateTime(dr["ExpiryDate"]) : (DateTime?)null
                    };
                }
            }

            return null;
        }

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

        public static List<UserDTO> GetAllUsers()
        {
            List<UserDTO> users = new List<UserDTO>();

            using (SqlConnection conn = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand("GetAllUsers", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    UserDTO user = new UserDTO
                    {
                        UserID = Convert.ToInt32(reader["UserID"]),
                        UserName = reader["UserName"].ToString(),
                        UserEmail = reader["UserEmail"].ToString(),
                        UserTypeName = reader["UserTypeName"].ToString(),
                        UserTypeCode = reader["UserTypeCode"].ToString(),
                        DepartmentID = reader["DepartmentID"] != DBNull.Value ? Convert.ToInt32(reader["DepartmentID"]) : (int?)null,
                        DepartmentName = reader["DepartmentName"].ToString(),
                        PositionID = reader["PositionID"] != DBNull.Value ? Convert.ToInt32(reader["PositionID"]) : (int?)null,
                        PositionName = reader["PositionName"].ToString(),
                        UserStatus = reader["UserStatus"].ToString(),
                        ExpiryDate = reader["ExpiryDate"] != DBNull.Value ? Convert.ToDateTime(reader["ExpiryDate"]) : (DateTime?)null,

                    };


                    users.Add(user);
                }
                reader.Close();
            }

            return users;
        }
    }
}
