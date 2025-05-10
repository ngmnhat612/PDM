using System.Collections.Generic;
using PDM.DTO;
using PDM.DAL;

namespace PDM.BLL
{
    public class NotificationBLL
    {
        /// <summary>
        /// Lấy danh sách thông báo của người dùng theo UserID
        /// </summary>
        /// <param name="userID">ID của người dùng đang đăng nhập</param>
        /// <returns>Danh sách thông báo</returns>
        public static List<Notification> GetNotificationsByUserID(int userID)
        {
            return NotificationDAL.GetNotificationsByUserID(userID);
        }

        /// <summary>
        /// Lấy danh sách thông báo chưa đọc của người dùng theo UserID
        /// </summary>
        /// <param name="userID">ID của người dùng đang đăng nhập</param>
        /// <returns>Danh sách thông báo chưa đọc</returns>
        public static List<Notification> GetUnreadNotificationsByUserID(int userID)
        {
            return NotificationDAL.GetUnreadNotificationsByUserID(userID);
        }


        public static void MarkNotificationAsRead(int notificationID, int userID)
        {
            NotificationDAL.MarkNotificationAsRead(notificationID, userID);
        }

        /// <summary>
        /// Kiểm tra và gửi cảnh báo hết hạn hồ sơ
        /// </summary>
        public static void CheckAndSendExpiryWarnings()
        {
            NotificationDAL.CheckAndSendExpiryWarnings();
        }
    }
}
