using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    internal class UpdatePasswordBLL
    {
        public static User UpdatePassword(string email, string newPassword)
        {
            {
                string matKhauBam = SecurityHelper.ComputeSHA256Hash(newPassword);
                // Call the stored procedure to update the password
                bool passwordUpdate = UpdatePasswordDAL.UpdatePassword(email, matKhauBam);
                if (passwordUpdate)
                {
                    return new User { UserEmail = email }; // Corrected property name to 'UserEmail'  
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
