using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class UserBLL
    {
        /// <summary>
        /// Kiểm tra đăng nhập với email và mật khẩu gốc (chưa mã hóa)
        /// </summary>
        /// <param name="email">Email đăng nhập</param>
        /// <param name="matKhauGoc">Mật khẩu người dùng nhập</param>
        /// <returns>User nếu hợp lệ, null nếu sai</returns>
        public static User GetUserByEmailAndPassword(string email, string matKhauGoc)
        {
            // Mã hóa mật khẩu đầu vào
            string matKhauBam = SecurityHelper.ComputeSHA256Hash(matKhauGoc);

            // Gọi DAL kiểm tra
            return UserDAL.GetUserByEmailAndPassword(email, matKhauBam);
        }

        /// <summary>
        /// Lấy hồ sơ người dùng theo UserID
        /// </summary>
        public static UserProfile GetUserProfile(int userID)
        {
            return UserDAL.GetUserProfile(userID);
        }
        /// <summary>
        /// Cập nhật tên người dùng
        /// </summary>
        public static bool UpdateUserName(int userID, string newUserName)
        {
            return UserDAL.UpdateUserName(userID, newUserName);
        }
    }
}
