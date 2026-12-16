using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace BookStore.Core.Logic
{
    public class EmailService
    {
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _senderEmail;
        private readonly string _appPassword;

        public EmailService(
            string smtpHost,
            int smtpPort,
            string senderEmail,
            string appPassword)
        {
            _smtpHost = smtpHost;
            _smtpPort = smtpPort;
            _senderEmail = senderEmail;
            _appPassword = appPassword;
        }

        public async Task<bool> SendInvoiceAsync(
            string recipientEmail,
            string subject,
            string invoiceText)
        {
            try
            {
                using MailMessage message = new MailMessage();

                message.From = new MailAddress(_senderEmail);
                message.To.Add(recipientEmail);
                message.Subject = subject;
                message.Body = invoiceText;
                message.IsBodyHtml = false;

                using SmtpClient client = new SmtpClient(
                    _smtpHost, _smtpPort);

                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(
                    _senderEmail, _appPassword);

                await client.SendMailAsync(message);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
