using System;
using System.Net;
using System.Net.Mail;

public class EmailService
{
    public static void SendVerificationCode(string toEmail, string code)
    {
        MailMessage mail = new MailMessage();
        mail.From = new MailAddress("ngmnhat.612@gmail.com", "Admin");
        mail.To.Add(toEmail);
        mail.Subject = "Mã xác nhận khôi phục mật khẩu";
        mail.Body = $"Mã xác nhận của bạn là: {code}";

        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
        smtp.Credentials = new NetworkCredential("ngmnhat.612@gmail.com", "drxt ffnn uesg yinv");
        smtp.EnableSsl = true;

        smtp.Send(mail);
    }

    public static string GenerateVerificationCode()
    {
        Random rand = new Random();
        return rand.Next(100000, 999999).ToString();
    }

}
