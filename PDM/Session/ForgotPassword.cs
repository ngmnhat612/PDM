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

namespace PDM.Session
{
    internal class ForgotPassword
    {
        [DllImport("kernel32.dll")]
        static extern bool SetConsoleOutputCP(uint wCodePageID);

        public string Email { get; set; }
        public string VerificationCode { get; set; }
        public DateTime ExpirationTime { get; set; }
        public bool IsVerified { get; set; }

        public void SendVerificationCode(string email)
        {
            SetConsoleOutputCP(65001); // Set console output to UTF-8
            Email = email;
            VerificationCode = GenerateVerificationCode();
            ExpirationTime = DateTime.Now.AddMinutes(5);
            Properties.Settings.Default.ExpirationTime = ExpirationTime;
            Properties.Settings.Default.Save();
            IsVerified = false;
            UserCredential credential;
            Properties.Settings.Default.VCode = VerificationCode;
            Properties.Settings.Default.Save();

            // Read your credentials file  
            using (FileStream stream = new FileStream(AppDomain.CurrentDomain.BaseDirectory + @"/credentials.json", FileMode.Open, FileAccess.Read))
            {
                string path = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
                path = Path.Combine(path, ".credentials/gmail-dotnet-quickstart.json");
                credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    new[] { GmailService.Scope.GmailSend },
                    "user",
                    CancellationToken.None,
                    new FileDataStore(path, true)).Result;
            }

            string subject = "Reset Password Request";
            //string encodedSubject = HttpUtility.UrlEncode(subject); // Encode subject to prevent issues with special characters
            string messageBody = $"<p>Bạn đang nhận email này vì bạn đã yêu cầu đặt lại mật khẩu cho tài khoản người dùng của bạn trên phần mềm PDM.</p><p>Đây là mã xác thực của bạn: {VerificationCode}</p><p>Mã xác thực có hiệu lực trong vòng 5 phút.</p>";
            string message = $"To: {email}\r\nSubject: {subject}\r\nContent-Type: text/html; charset=utf-8\r\n\r\n{messageBody}";

            // Call your Gmail service  
            var service = new GmailService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "GmailApp"
            });

            var msg = new Google.Apis.Gmail.v1.Data.Message();
            msg.Raw = Base64UrlEncode(message);
            service.Users.Messages.Send(msg, "me").Execute();
        }

        private string GenerateVerificationCode()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        private string Base64UrlEncode(string input)
        {
            var data = Encoding.UTF8.GetBytes(input);
            return Convert.ToBase64String(data).Replace("+", "-").Replace("/", "_").Replace("=", "");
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
