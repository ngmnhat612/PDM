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
