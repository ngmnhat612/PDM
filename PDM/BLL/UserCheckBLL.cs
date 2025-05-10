using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class UserCheckBLL
    {
        public static User CheckEmail(string email)
        {
            // Call the stored procedure to check if the email exists  
            bool emailExists = UserCheckDAL.CheckEmail(email);

            // If email exists, return a new User object or null based on your application's logic  
            if (emailExists)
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