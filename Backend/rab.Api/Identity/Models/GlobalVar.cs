#nullable disable
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Models
{
    public static class GlobalVar
    {
        public static string ApplicationName { get; set; } = "RAB Officer Imformation Management System";
        public static string UserId { get; set; } = string.Empty;
        public static string UserName { get; set; } = string.Empty;
        public static string Org { get; set; } = string.Empty;
        public static string OrgFullName { get; set; } = string.Empty;
        public static string DbConnection { get; set; } = Environment.GetEnvironmentVariable("DbConnection");
        public static string TokenLive { get; set; } = Environment.GetEnvironmentVariable("TokenLive");
        public static string RefreshTokenLive { get; set; } = Environment.GetEnvironmentVariable("RefreshTokenLive");
        // Azure Communication Services email transport - replaced by the RAB on-prem SMTP relay below.
        //public static string EmailConnectionString { get; set; } = Environment.GetEnvironmentVariable("EmailConnectionString");

        // RAB on-prem SMTP relay, used for password-reset and confirmation mail.
        // Overwritten from the "SmtpSettings" configuration section at startup (Program.cs);
        // the environment-variable defaults keep the API runnable without those entries.
        public static string SmtpServer { get; set; } = Environment.GetEnvironmentVariable("SmtpServer");
        public static int SmtpPort { get; set; } = 465;
        public static string SmtpSecureSocketOptions { get; set; } = "SslOnConnect";
        public static string SmtpSenderName { get; set; } = "RAB";
        public static string SmtpSenderEmail { get; set; } = Environment.GetEnvironmentVariable("SmtpSenderEmail");
        public static string SmtpUsername { get; set; } = Environment.GetEnvironmentVariable("SmtpUsername");
        public static string SmtpPassword { get; set; } = Environment.GetEnvironmentVariable("SmtpPassword");
        public static bool SmtpAllowInvalidCertificate { get; set; }
        public static int SmtpTimeoutSeconds { get; set; } = 30;

        // Recipient domains the relay will actually deliver to. An empty array means
        // "no restriction", which is the correct setting for any relay that accepts
        // outbound mail.
        public static string[] SmtpDeliverableDomains { get; set; } = Array.Empty<string>();

        //public static string PayPalClientId { get; set; } = Environment.GetEnvironmentVariable("PayPalClientId");
        //public static string PayPalSecret { get; set; } = Environment.GetEnvironmentVariable("PayPalSecret");
        //public static string TokenSandbox { get; set; } = Environment.GetEnvironmentVariable("TokenSandbox");
        //public static string AuthorizationId { get; set; } = Environment.GetEnvironmentVariable("AuthorizationId");
        //public static string PayPalUrl { get; set; } = Environment.GetEnvironmentVariable("PayPalUrl");
        //public static string PayPalMode { get; set; } = Environment.GetEnvironmentVariable("PayPalMode");   
    }
}
