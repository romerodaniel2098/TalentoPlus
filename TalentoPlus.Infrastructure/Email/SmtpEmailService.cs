using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Options;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Infrastructure.Options;

namespace TalentoPlus.Infrastructure.Email;

public class SmtpEmailService : IEmailService
{
    private readonly SmtpOptions _opt;

    public SmtpEmailService(IOptions<SmtpOptions> opt)
    {
        _opt = opt.Value;
    }

    public async Task SendWelcomeAsync(string toEmail, string fullName)
    {
        if (string.IsNullOrWhiteSpace(_opt.Host) ||
            string.IsNullOrWhiteSpace(_opt.User) ||
            string.IsNullOrWhiteSpace(_opt.Pass))
        {
            throw new InvalidOperationException("SMTP no configurado.");
        }

        var from = string.IsNullOrWhiteSpace(_opt.From) ? _opt.User : _opt.From;

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(from));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = "Bienvenido a TalentoPlus";

        message.Body = new TextPart("plain")
        {
            Text = $"Hola {fullName}, tu registro fue exitoso. Ya podrás autenticarte cuando esté habilitado."
        };

        using var client = new SmtpClient();
        await client.ConnectAsync(_opt.Host, _opt.Port, MailKit.Security.SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_opt.User, _opt.Pass);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}