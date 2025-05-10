using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PDM.DTO;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace PDM.DAL
{
    //public class UserCheckDAL
    //{
    //    /// <summary>
    //    /// Kiểm tra xem email có tồn tại trong hệ thống hay không
    //    /// </summary>
    //    /// <param name="email">Email cần kiểm tra</param>
    //    /// <returns>True nếu email tồn tại, False nếu không</returns>
    //    public static bool CheckEmail(string email)
    //    {
    //        try
    //        {
    //            using (SqlConnection con = Database.GetConnection())
    //            using (SqlCommand cmd = new SqlCommand("sp_CheckEmail", con))
    //            {
    //                cmd.CommandType = CommandType.StoredProcedure;
    //                cmd.Parameters.AddWithValue("@Email", email);
    //                con.Open();
    //                int count = cmd.ExecuteScalar() as int? ?? 0;
    //                Console.WriteLine("Số lượng email tìm thấy: " + count);
    //                return count > 0;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            MessageBox.Show("Đã xảy ra lỗi khi kiểm tra email: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //            return false;
    //        }
    //    }
    //}

    public class UserCheckDAL
    {
        public static bool CheckEmail(string email)
        {
            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand command = new SqlCommand("sp_CheckEmail", con))
            {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Email", email);

                    SqlParameter returnValue = new SqlParameter();
                    returnValue.Direction = ParameterDirection.ReturnValue;
                    command.Parameters.Add(returnValue);

                    con.Open();
                    command.ExecuteNonQuery();

                    return (int)returnValue.Value > 0;
            }
        }
    }

}
