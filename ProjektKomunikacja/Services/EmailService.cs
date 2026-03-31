using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace ProjektKomunikacja.Services
{
    public class EmailService
    {
        private readonly string _smtpServer = "smtp.gmail.com";
        private readonly int _port = 587;
        private readonly string _senderEmail = "youraddress@gmail.com";
        private readonly string _senderPassword = "____ ____ ____ ____";

        private async Task SendEmailAsync(string receiverEmail, string receiverName, string subject, string htmlContent)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Biuro Podróży", _senderEmail));
            message.To.Add(new MailboxAddress(receiverName, receiverEmail));
            message.Subject = subject;

            message.Body = new TextPart("html") { Text = htmlContent };

            using var client = new MailKit.Net.Smtp.SmtpClient();
            try
            {
                await client.ConnectAsync(_smtpServer, _port, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_senderEmail, _senderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd SMTP: {ex.Message}");
            }
        }

        public async Task SendWelcomeEmailAsync(string email, string name)
        {
            string body = $@"
                <h1>Witaj {name}!</h1>
                <p>Dziękujemy za zarejestrowanie się w naszym serwisie.</p>
                <p>Twoje konto zostało pomyślnie utworzone.</p>";

            await SendEmailAsync(email, name, "Witamy w Biurze Podróży!", body);
        }

        public async Task SendReservationConfirmationAsync(string email, string name, string tourName, DateTime date, int places, decimal price)
        {
            string body = $@"
                <h2 style='color: #28a745;'>Potwierdzenie Rezerwacji</h2>
                <p>Witaj {name}, Twoja rezerwacja została przyjęta.</p>
                <hr>
                <p><strong>Wycieczka:</strong> {tourName}</p>
                <p><strong>Data:</strong> {date.ToShortDateString()}</p>
                <p><strong>Liczba miejsc:</strong> {places}</p>
                <p><strong>Suma do zapłaty:</strong> {price:N2} PLN</p>
                <hr>
                <p>Dziękujemy za wybranie naszych usług!</p>";

            await SendEmailAsync(email, name, $"Potwierdzenie: {tourName}", body);
        }


    }
}