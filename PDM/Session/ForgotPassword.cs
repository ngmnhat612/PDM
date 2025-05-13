using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Google.Apis.Auth.OAuth2;
using System.IO;
using System.Threading;
using Google.Apis.Gmail.v1;
using Google.Apis.Util.Store;
using Google.Apis.Services;
using System.Runtime.InteropServices;
using System.Web;
using PDM.DTO;

namespace PDM.Session
{
    internal class ForgotPassword
    {
        public string Email { get; set; }
        public string VerificationCode { get; set; }
        public DateTime ExpirationTime { get; set; }
        public bool IsVerified { get; set; }

        EmailHandling emailHandling = new EmailHandling();

        public void SendVerificationCode(string email)
        {
            VerificationCode = GenerateVerificationCode();
            ExpirationTime = DateTime.Now.AddMinutes(5);
            Properties.Settings.Default.ExpirationTime = ExpirationTime;
            Properties.Settings.Default.Save();
            IsVerified = false;
            Properties.Settings.Default.VCode = VerificationCode;
            Properties.Settings.Default.Save();

            // Read your credentials file  
            emailHandling.InitializeEmailHandling();

            string subject = "Reset Password Request";
            string messageBody = "<html><body>" +
               "<p>Bạn đang nhận email này vì bạn đã yêu cầu đặt lại mật khẩu cho tài khoản người dùng của bạn trên phần mềm PDM.</p>" +
               $"<p>Đây là mã xác thực của bạn: <strong>{VerificationCode}</strong></p>" +
               "<p>Mã xác thực có hiệu lực trong vòng 5 phút.</p>" +
               "</body></html>";
            string message = $"To: {email}\r\nSubject: {subject}\r\nContent-Type: text/html; charset=utf-8\r\n\r\n{messageBody}";

            // Send the email using Gmail API  
            emailHandling.SendEmail(email, subject, messageBody);
        }

        private string GenerateVerificationCode()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public bool IsCodeExpired()
        {
            // Check if the current time is past the expiration time  
            bool isExpired = DateTime.Now > Properties.Settings.Default.ExpirationTime;

            // Only clear the verification code if it is expired  
            if (isExpired)
            {
                Properties.Settings.Default.VCode = "";
                Properties.Settings.Default.Save();
            }

            return isExpired;
        }
    }
}
