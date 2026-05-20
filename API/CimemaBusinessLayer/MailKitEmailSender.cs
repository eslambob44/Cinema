using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBusinessLayer
{
    public class MailKitEmailSender : IEmailSender
    {
        private readonly IOptions<EmailSettings> emailSettings;

        public MailKitEmailSender(IOptions<EmailSettings> _emailSettings)
        {
            emailSettings = _emailSettings;
        }

        async public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Eslam", emailSettings.Value.FromEmail));
            message.To.Add(new MailboxAddress(email, email));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = htmlMessage };

            // Send the message
            using (var client = new SmtpClient())
            {
                // Connect and authenticate (use SecureSocketOptions.StartTls for port 587)
                await client.ConnectAsync(emailSettings.Value.SmtpServer, 587, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(emailSettings.Value.FromEmail, emailSettings.Value.AppPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }
    }
}
