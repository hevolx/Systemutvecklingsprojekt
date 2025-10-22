using MailKit.Security;
using MimeKit;
using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface IEmailService
    {
        /// <summary>
        /// Skickar email med anpassad bifogad fil
        /// Följer Open/Closed Principle - Utökar funktionalitet utan att ändra befintlig kod
        /// </summary>
        Task<bool> SendEmailWithAttachmentAsync(
            string fromEmail, 
            string toEmail, 
            string subject, 
            string body, 
            byte[] attachmentBytes, 
            string attachmentFileName);

        /// <summary>
        /// Skickar statistikrapport via email med PDF-bilaga
        /// </summary>
        Task<bool> SendStatisticsReportAsync(string recipientEmail, byte[] pdfContent, string subject, string restaurantName, string period);

        /// <summary>
        /// Skickar CSV-bokföringsfil via email
        /// </summary>
        Task<bool> SendTransactionFileAsync(string recipientEmail, string csvContent, string fileName);
    }
}
