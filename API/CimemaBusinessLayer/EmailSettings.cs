using Microsoft.Extensions.Options;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;



namespace CinemaBusinessLayer
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public string FromEmail { get; set; }
        public string AppPassword { get; set; }
    }


    public class EmailServices: IEmailSender
    {

        static public bool ValidateEmailRegex(string Email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(Email, pattern);
        }
        public EmailServices(IOptions<EmailSettings> _emailSettings)
        {
            EmailSettings = _emailSettings;
        }

        public IOptions<EmailSettings> EmailSettings { get; }

        public void SendEmail(string toEmail , string Subject , string Body)
        {
            EmailSettings emailSettings = EmailSettings.Value;
            string fromEmail = emailSettings.FromEmail;  
            string fromPassword = emailSettings.AppPassword;       

            MailMessage message = new MailMessage();
            message.From = new MailAddress(fromEmail);
            message.To.Add(toEmail);
            message.Subject = Subject;
            message.Body = Body;

            using (SmtpClient smtp = new SmtpClient(emailSettings.SmtpServer, 587))
            {
                smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
                smtp.EnableSsl = true;

                smtp.Send(message);
            }
        }

        public void SendVerificationEmail(string toEmail, int code)
        {

            SendEmail(toEmail, "Email Verification", $"Your verification code is: {code}");
            clsEmailVerification emailVerification = new clsEmailVerification();
            emailVerification.Code = code;
            emailVerification.Email = toEmail;
            emailVerification.ExpirationDate = DateTime.Now.AddMinutes(10);
            emailVerification.Save();

        }

        async public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            await Task.Run(() => SendEmail(email, subject, htmlMessage));
        }
    }



}
