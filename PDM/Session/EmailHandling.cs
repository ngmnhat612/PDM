using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Services;
using Google.Apis.Util.Store;

namespace PDM.Session
{
    public class EmailHandling
    {
        private UserCredential credential;
        // Send an email using Gmail API  
        public void SendEmail(string email, string subject, string messageBody)
        {
            //if (string.IsNullOrWhiteSpace(email))
            //    throw new ArgumentException("Email cannot be null or empty.", nameof(email));
            //if (string.IsNullOrWhiteSpace(subject))
            //    throw new ArgumentException("Subject cannot be null or empty.", nameof(subject));
            //if (string.IsNullOrWhiteSpace(body))
            //    throw new ArgumentException("Body cannot be null or empty.", nameof(body));

            string message = $"To: {email}\r\nSubject: {subject}\r\nContent-Type: text/html; charset=utf-8\r\n\r\n{messageBody}";
            var service = InitializeEmailHandling();
            var msg = new Google.Apis.Gmail.v1.Data.Message();
            msg.Raw = Base64UrlEncode(message);
            service.Users.Messages.Send(msg, "me").Execute();
        }

        // Read your credentials file
        public GmailService InitializeEmailHandling()
        {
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

            return new GmailService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "GmailApp"
            });
        }

        // Encode a string to Base64 URL format  
        private string Base64UrlEncode(string input)
        {
            var data = Encoding.UTF8.GetBytes(input);
            return Convert.ToBase64String(data).Replace("+", "-").Replace("/", "_").Replace("=", "");
        }
    }
}
