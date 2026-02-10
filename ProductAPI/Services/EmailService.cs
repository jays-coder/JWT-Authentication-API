using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;

namespace ProductAPI.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmail(string toEmail, string link)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_config["Email:From"]));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = "Verify Email";

            email.Body = new TextPart(TextFormat.Html)
            {
                Text = $"Click to verify email <a href='{link}'>Verify</a>"
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, false);
            await smtp.AuthenticateAsync(_config["Email:From"], _config["Email:Password"]);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
