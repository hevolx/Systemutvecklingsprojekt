using EmployeePresentation.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att skicka email med statistikrapporter
    /// Följer Single Responsibility - Ansvarar endast för email-funktionalitet
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _senderEmail;
        private readonly string _senderPassword;

        public EmailService()
        {
            // OBSERVERA: I produktionsmiljö bör dessa hämtas från konfigurationsfil eller environment variables
            // För demo-syfte används hårdkodade värden
            _smtpServer = "smtp.gmail.com";  // Exempel: Gmail SMTP
            _smtpPort = 587;
            _senderEmail = "restonation@gmail.com";  // Byt till rätt email
            _senderPassword = "your_app_password_here";  // Använd App Password för Gmail
        }

        public EmailService(string smtpServer, int smtpPort, string senderEmail, string senderPassword)
        {
            _smtpServer = smtpServer;
            _smtpPort = smtpPort;
            _senderEmail = senderEmail;
            _senderPassword = senderPassword;
        }

        /// <summary>
        /// Skickar email med anpassad bifogad fil
        /// Följer Open/Closed Principle - Utökar funktionalitet utan att ändra befintlig kod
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
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("", fromEmail));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = subject;

                var builder = new BodyBuilder
                {
                    TextBody = body  // Använd TextBody för enkel text
                };

                // Lägg till PDF-bilaga
                builder.Attachments.Add(attachmentFileName, attachmentBytes, new ContentType("application", "pdf"));

                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(_smtpServer, _smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_senderEmail, _senderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return true;
            }
            catch (Exception ex)
            {
                // Logga felet
                Console.WriteLine($"Email kunde inte skickas: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Skickar statistikrapport via email med PDF-bilaga
        /// </summary>
        public async Task<bool> SendStatisticsReportAsync(string recipientEmail, byte[] pdfContent, string subject, string restaurantName, string period)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("RestoNation System", _senderEmail));
                message.To.Add(new MailboxAddress("", recipientEmail));
                message.Subject = subject;

                var builder = new BodyBuilder
                {
                    HtmlBody = CreateEmailBody(restaurantName, period)
                };

                // Lägg till PDF-bilaga
                var fileName = $"Statistik_{restaurantName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                builder.Attachments.Add(fileName, pdfContent, new ContentType("application", "pdf"));

                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(_smtpServer, _smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_senderEmail, _senderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return true;
            }
            catch (Exception ex)
            {
                // Logga felet
                Console.WriteLine($"Email kunde inte skickas: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Skickar CSV-bokföringsfil via email
        /// </summary>
        public async Task<bool> SendTransactionFileAsync(string recipientEmail, string csvContent, string fileName)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("RestoNation System", _senderEmail));
                message.To.Add(new MailboxAddress("", recipientEmail));
                message.Subject = $"Bokföringsfil - {DateTime.Today:yyyy-MM-dd}";

                var builder = new BodyBuilder
                {
                    HtmlBody = @"
                        <html>
                        <body style='font-family: Arial, sans-serif;'>
                            <h2 style='color: #3498db;'>Bokföringsfil - Dagens transaktioner</h2>
                            <p>Hej,</p>
                            <p>Bifogat finner du dagens bokföringsfil med alla transaktioner.</p>
                            <p><strong>Datum:</strong> " + DateTime.Today.ToString("yyyy-MM-dd") + @"</p>
                            <hr style='border: 1px solid #ecf0f1;'/>
                            <p style='color: #7f8c8d; font-size: 12px;'>Detta är ett automatiskt email från RestoNation-systemet.</p>
                        </body>
                        </html>"
                };

                // Lägg till CSV-bilaga
                var contentType = new ContentType("text", "csv");
                builder.Attachments.Add(fileName, System.Text.Encoding.UTF8.GetBytes(csvContent), contentType);

                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(_smtpServer, _smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_senderEmail, _senderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email kunde inte skickas: {ex.Message}");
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
