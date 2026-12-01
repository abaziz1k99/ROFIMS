using System;
using System.Collections.Generic;
//using Azure;
//using Azure.Communication.Email;
using Identity.Models;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

// Mail settings come from the "SmtpSettings" configuration section (see Program.cs).
namespace Services
{
    public class IdentityEmailSender : IEmailSender<ApplicationUser>
    {
        // ---- Azure Communication Services transport (replaced by the RAB on-prem SMTP relay) ----
        //private readonly EmailClient emailClient;
        //private readonly string connectionString = GlobalVar.EmailConnectionString;
        //public IdentityEmailSender()
        //{
        //    emailClient = new EmailClient(connectionString);
        //}

        public async Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink)
        {
            string htmlContent = $"<!DOCTYPE html>\r\n<html>\r\n<head>\r\n  <meta charset=\"UTF-8\" />\r\n  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"/>\r\n  <title>Confirm Your Email</title>\r\n  <style>\r\n    body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 0; }}\r\n    .container {{ max-width: 600px; margin: auto; background: #ffffff; padding: 20px; border-radius: 8px; }}\r\n    .header {{ background-color: #0078D4; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; }}\r\n    .content {{ padding: 20px; text-align: center; }}\r\n    .button {{ background-color: #0078D4; color: white; padding: 12px 24px; text-decoration: none; border-radius: 4px; display: inline-block; margin-top: 20px; }}\r\n    .footer {{ font-size: 12px; color: #888888; text-align: center; padding: 20px; }}\r\n  </style>\r\n</head>\r\n<body>\r\n  <div class=\"container\">\r\n    <div class=\"header\">\r\n      <h1>Confirm Your Email</h1>\r\n    </div>\r\n    <div class=\"content\">\r\n      <p>Hi there,</p>\r\n      <p>Thanks for signing up/Register. Please confirm your email address by clicking the button below.</p>\r\n      <a href=\"{confirmationLink}\" class=\"button\">Confirm Email</a>\r\n      <p>If you didn’t create an account, you can safely ignore this email.</p>\r\n    </div>\r\n    <div class=\"footer\">\r\n      &copy; 2025 Your Company. All rights reserved.\r\n    </div>\r\n  </div>\r\n</body>\r\n</html>";
            await SendEmailAsync(user.Email ?? "nasimg@msn.com", "Confirm your email", htmlContent);
        }
        public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink) =>
            SendEmailAsync(user.Email ?? "nasimg@msn.com", "Reset your password", $"Please reset your password by <a href='{resetLink}'>clicking here</a>.");

        public async Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode)
        {
            string htmlContext = $"<!DOCTYPE html>\r\n<html>\r\n<head>\r\n  <meta charset=\"UTF-8\" />\r\n  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"/>\r\n  <title>Password Reset</title>\r\n  <style>\r\n    body {{ font-family: Arial, sans-serif; background-color: #f2f2f2; margin: 0; padding: 0; }}\r\n    .container {{ max-width: 600px; margin: auto; background: #ffffff; padding: 20px; border-radius: 8px; }}\r\n    .header {{ background-color: #0078D4; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; }}\r\n    .content {{ padding: 20px; text-align: center; }}\r\n    .token-box {{ background-color: #f4f4f4; padding: 15px; font-size: 20px; font-weight: bold; border-radius: 4px; display: inline-block; margin: 20px 0; word-wrap: break-word; overflow-wrap: break-word; word-break: break-word;}}\r\n    .footer {{ font-size: 12px; color: #888888; text-align: center; padding: 20px; }}\r\n  </style>\r\n</head>\r\n<body>\r\n  <div class=\"container\">\r\n    <div class=\"header\">\r\n      <h1>Password Reset Request</h1>\r\n    </div>\r\n    <div class=\"content\">\r\n      <p>Hello,</p>\r\n      <p>You have received a request to reset your password. Use the token below to proceed:</p>\r\n      <div class=\"token-box\">{resetCode}</div>\r\n      <p>This token is valid for the next 15 minutes. If you didn’t request this, you can safely ignore this email.</p>\r\n    </div>\r\n    <div class=\"footer\">\r\n      &copy; 2025 Your Company. All rights reserved.\r\n    </div>\r\n  </div>\r\n</body>\r\n</html>";
            await SendEmailAsync(user.Email ?? "nasimg@msn.com", "Forgot your password", htmlContext);
        }
        private async Task SendEmailAsync(string email, string subject, string htmlContent)
        {
            try
            {
                // ---- Azure Communication Services transport (replaced by the RAB on-prem SMTP relay) ----
                //EmailSendOperation emailSendOperation = await emailClient.SendAsync(
                //    WaitUntil.Completed,
                //    senderAddress: "DoNotReply@160859cd-4822-41bb-a335-dc8dc7f36cdf.azurecomm.net",
                //    recipientAddress: email,
                //    subject: subject,
                //    htmlContent: htmlContent,
                //    plainTextContent: htmlContent);
                ////await Task.Delay(1000);

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(GlobalVar.SmtpSenderName ?? string.Empty, GlobalVar.SmtpSenderEmail));
                message.To.Add(MailboxAddress.Parse(email));
                message.Subject = subject;
                message.Body = new BodyBuilder
                {
                    HtmlBody = htmlContent,
                    TextBody = htmlContent,
                }.ToMessageBody();

                using var client = new SmtpClient
                {
                    Timeout = GlobalVar.SmtpTimeoutSeconds * 1000,
                };

                // The relay is reached by bare IP on the internal network, so its certificate can
                // never match a hostname and revocation lists are usually unreachable from there.
                if (GlobalVar.SmtpAllowInvalidCertificate)
                {
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    client.CheckCertificateRevocation = false;
                }

                // 465 -> SslOnConnect (implicit TLS), 587 -> StartTls.
                var socketOptions = Enum.TryParse<SecureSocketOptions>(
                    GlobalVar.SmtpSecureSocketOptions, ignoreCase: true, out var parsedOptions)
                        ? parsedOptions
                        : SecureSocketOptions.SslOnConnect;

                await client.ConnectAsync(GlobalVar.SmtpServer, GlobalVar.SmtpPort, socketOptions);

                // An IP-whitelisted relay advertises no AUTH; only authenticate when credentials exist.
                if (!string.IsNullOrEmpty(GlobalVar.SmtpUsername))
                {
                    await client.AuthenticateAsync(GlobalVar.SmtpUsername, GlobalVar.SmtpPassword);
                }

                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while sending the email. \n" +ex.ToString());
                throw;
            }
        }
    }
 
}