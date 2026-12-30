using EmployeePresentation.Services.Interfaces;
using System.Net;
using System.Net.Mail;
using System.IO;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att skicka email med statistikrapporter
    /// Följer Single Responsibility - Ansvarar endast för email-funktionalitet
    /// </summary>
    public class EmailService : IEmailService
    {
        // GMAIL-INSTÄLLNINGAR (alternativ till Outlook)
        private readonly string _senderEmail = "systemvetarerestonation@gmail.com";  // BYT TILL DIN GMAIL
        private readonly string _senderPassword = "iudh pvgj eoil xvzj";  // App-lösenord från Gmail
        private readonly string _smtpServer = "smtp.gmail.com";
        private readonly int _smtpPort = 587;

        /// <summary>
        /// Skickar enkelt email (används av EmailDialog)
        /// </summary>
        public async Task SendEmailAsync(string email, string subject, string message)
        {
            using var client = new SmtpClient(_smtpServer, _smtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_senderEmail, _senderPassword)
            };

            await client.SendMailAsync(
               new MailMessage(_senderEmail, email, subject, message));
        }

        /// <summary>
        /// Skickar email med anpassad bifogad fil
        /// </summary>
        public async Task<bool> SendEmailWithAttachmentAsync(
            string fromEmail,
            string toEmail,
            string subject,
            string body,
            byte[] attachmentBytes,
            string attachmentFileName)
        {
            try
            {
                using var client = new SmtpClient(_smtpServer, _smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(_senderEmail, _senderPassword)
                };

                using var message = new MailMessage(_senderEmail, toEmail, subject, body);

                // Lägg till PDF-bilaga
                using var attachmentStream = new MemoryStream(attachmentBytes);
                var attachment = new Attachment(attachmentStream, attachmentFileName, "application/pdf");
                message.Attachments.Add(attachment);

                await client.SendMailAsync(message);
                return true;
            }
            
            catch (Exception ex)
            {
                Console.WriteLine($"Allmant fel vid emailskickning: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                System.Windows.MessageBox.Show(
                  $"Ett oväntat fel uppstod:\n\n{ex.Message}",
              "Fel",
                   System.Windows.MessageBoxButton.OK,
                 System.Windows.MessageBoxImage.Error);

                return false;
            }
        }

        /// <summary>
        /// Skickar statistikrapport via email med PDF-bilaga
        /// </summary>
        public async Task<bool> SendStatisticsReportAsync(
            string recipientEmail,
            byte[] pdfContent,
            string subject,
            string restaurantName,
            string period)
        {
            try
            {
                using var client = new SmtpClient(_smtpServer, _smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(_senderEmail, _senderPassword)
                };

                using var message = new MailMessage(_senderEmail, recipientEmail)
                {
                    Subject = subject,
                    Body = CreateEmailBody(restaurantName, period),
                    IsBodyHtml = true
                };

                // Lägg till PDF-bilaga
                var fileName = $"Statistik_{restaurantName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                using var attachmentStream = new MemoryStream(pdfContent);
                var attachment = new Attachment(attachmentStream, fileName, "application/pdf");
                message.Attachments.Add(attachment);

                await client.SendMailAsync(message);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email kunde inte skickas: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Skickar CSV-bokföringsfil via email
        /// </summary>
        public async Task<bool> SendTransactionFileAsync(
            string recipientEmail,
            string csvContent,
            string fileName)
        {
            try
            {
                using var client = new SmtpClient(_smtpServer, _smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(_senderEmail, _senderPassword)
                };

                using var message = new MailMessage(_senderEmail, recipientEmail)
                {
                    Subject = $"Bokföringsfil - {DateTime.Today:yyyy-MM-dd}",
                    Body = @"
                        <html>
                        <body style='font-family: Arial, sans-serif;'>
                        <h2 style='color: #3498db;'>Bokföringsfil - Dagens transaktioner</h2>
                        <p>Hej,</p>
                        <p>Bifogat finner du dagens bokföringsfil med alla transaktioner.</p>
                        <p><strong>Datum:</strong> " + DateTime.Today.ToString("yyyy-MM-dd") + @"</p>
                        <hr style='border: 1px solid #ecf0f1;'/>
                        <p style='color: #7f8c8d; font-size: 12px;'>Detta är ett automatiskt email från RestoNation-systemet.</p>
                        </body>
                        </html>",
                    IsBodyHtml = true
                };

                // Lägg till CSV-bilaga
                var csvBytes = System.Text.Encoding.UTF8.GetBytes(csvContent);
                using var attachmentStream = new MemoryStream(csvBytes);
                var attachment = new Attachment(attachmentStream, fileName, "text/csv");
                message.Attachments.Add(attachment);

                await client.SendMailAsync(message);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email kunde inte skickas: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        private string CreateEmailBody(string restaurantName, string period)
        {
            return $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #3498db;'>Statistikrapport - {restaurantName}</h2>
                    <p>Hej,</p>
                    <p>Bifogat finner du statistikrapporten för <strong>{period}</strong>.</p>
                    <p>Rapporten innehåller:</p>
                    <ul>
                    <li>Bokningsstatistik</li>
                    <li>Produktförsäljning (Mat, Alkohol, Alkoholfritt)</li>
                    <li>Försäljningsöversikt</li>
                    <li>Servitörsstatistik</li>
                    </ul>
                    <hr style='border: 1px solid #ecf0f1; margin: 20px 0;'/>
                    <p style='color: #7f8c8d; font-size: 12px;'>
                    Detta är ett automatiskt genererat email från RestoNation-systemet.<br/>
                    Genererad: {DateTime.Now:yyyy-MM-dd HH:mm:ss}
                    </p>
                    </div>
                    </body>
                    </html>";
        }
    }
}
