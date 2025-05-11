using System.Collections.Generic;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class UserBLL
    {
        private readonly UserDAL _userDAL;

        public UserBLL()
        {
            _userDAL = new UserDAL();
        }

        /// <summary>
        /// Lấy toàn bộ danh sách người dùng
        /// </summary>
        public List<UserDTO> GetAllUsers()
        {
            return UserDAL.GetAllUsers();
        }

        /// <summary>
        /// Kiểm tra đăng nhập với email và mật khẩu gốc (chưa mã hóa)
        /// </summary>
        /// <param name="email">Email đăng nhập</param>
        /// <param name="matKhauGoc">Mật khẩu người dùng nhập</param>
        /// <returns>User nếu hợp lệ, null nếu sai</returns>
        public static UserDTO GetUserByEmailAndPassword(string email, string matKhauGoc)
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
    }
}
