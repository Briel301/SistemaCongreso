using Microsoft.Extensions.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using CongressSystem.Models;

namespace CongressSystem.Services
{
    public class EmailService
    {

        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public bool Enviar(EmailDTO correo)
        {
            try
            {
                var email = new MimeMessage();

                string senderName = _config["SmtpSettings:SenderName"];
                string senderEmail = _config["SmtpSettings:SenderEmail"];
                string server = _config["SmtpSettings:Server"];
                int port = int.Parse(_config["SmtpSettings:Port"]);
                string username = _config["SmtpSettings:Username"];
                string password = _config["SmtpSettings:Password"];

                email.From.Add(new MailboxAddress(senderName, senderEmail));
                email.To.Add(MailboxAddress.Parse(correo.To));
                email.Subject = correo.Subject;

                if (correo.LinkedResources != null && correo.LinkedResources.Count > 0)
                {
                    var builder = new BodyBuilder { HtmlBody = correo.Body };
                    foreach (var resource in correo.LinkedResources)
                    {
                        if (System.IO.File.Exists(resource.Value))
                        {
                            var linked = builder.LinkedResources.Add(resource.Value);
                            linked.ContentId = resource.Key;
                        }
                    }
                    email.Body = builder.ToMessageBody();
                }
                else
                {
                    email.Body = new TextPart(TextFormat.Html) { Text = correo.Body };
                }

                using var smtp = new SmtpClient();
                smtp.Connect(server, port, SecureSocketOptions.StartTls);
                smtp.Authenticate(username, password);
                smtp.Send(email);
                smtp.Disconnect(true);

                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
