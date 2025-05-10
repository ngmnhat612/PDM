using System;
using System.Security.Cryptography;
using System.Text;

namespace PDM.BLL
{
    public static class SecurityHelper
    {
        /// <summary>
        /// Mã hóa một chuỗi văn bản thành SHA256
        /// </summary>
        /// <param name="input">Chuỗi đầu vào (thường là mật khẩu gốc)</param>
        /// <returns>Chuỗi mã hóa SHA256 (hex string)</returns>
        public static string ComputeSHA256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha256.ComputeHash(bytes);

                // Chuyển mảng byte thành chuỗi hex
                StringBuilder builder = new StringBuilder();
                foreach (byte b in hash)
                {
                    builder.Append(b.ToString("x2")); // x2 = hex 2 chữ thường
                }

                return builder.ToString(); // Chuỗi hex dài 64 ký tự
            }
        }
    }
}
