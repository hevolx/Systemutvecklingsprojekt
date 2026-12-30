using EmployeePresentation.Services.Interfaces;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Webbversion av EmployeePresentation/Services/EmailService.cs. En webbläsare kan inte
    /// skicka e-post via SMTP, och inloggningsuppgifterna får inte hamna i den publika
    /// webbversionen. Utskicket simuleras därför: samma flöde och bekräftelse, men inget skickas.
    /// </summary>
    public class EmailService : IEmailService
    {
        private static readonly TimeSpan SimulatedDelay = TimeSpan.FromMilliseconds(600);

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            await Task.Delay(SimulatedDelay);
        }

        public async Task<bool> SendEmailWithAttachmentAsync(string fromEmail, string toEmail, string subject, string body, byte[] attachmentBytes, string attachmentFileName)
        {
            await Task.Delay(SimulatedDelay);
            return true;
        }

        public async Task<bool> SendStatisticsReportAsync(string recipientEmail, byte[] pdfContent, string subject, string restaurantName, string period)
        {
            await Task.Delay(SimulatedDelay);
            return true;
        }

        public async Task<bool> SendTransactionFileAsync(string recipientEmail, string csvContent, string fileName)
        {
            await Task.Delay(SimulatedDelay);
            return true;
        }
    }
}
