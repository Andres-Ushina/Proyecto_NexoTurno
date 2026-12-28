using MailKit.Net.Smtp;
using MailKit.Security;
using MailKit;
using Microsoft.Extensions.Options;
using MimeKit;
using NexoTurno.Application.Identity;

namespace NexoTurno.Infrastructure.Identity;

public sealed class SmtpAccountEmailSender(IOptions<SmtpEmailOptions> options) : IAccountEmailSender
{
    private readonly SmtpEmailOptions _options = options.Value;

    public async Task SendPasswordResetLinkAsync(
        string recipientEmail,
        string resetLink,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.SenderAddress))
        {
            throw new InvalidOperationException("SMTP settings are not configured.");
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_options.SenderName, _options.SenderAddress));
        message.To.Add(MailboxAddress.Parse(recipientEmail));
        message.Subject = "Recuperación de contraseña de NexoTurno";

        var safeLink = System.Net.WebUtility.HtmlEncode(resetLink);
        message.Body = new BodyBuilder
        {
            TextBody = $"Para cambiar tu contraseña de NexoTurno, abre este enlace: {resetLink}\n" +
                       "Si no solicitaste el cambio, ignora este mensaje.",
            HtmlBody = $"<p>Solicitaste cambiar la contraseña de NexoTurno.</p>" +
                       $"<p><a href=\"{safeLink}\">Crear una contraseña nueva</a></p>" +
                       "<p>Si no solicitaste el cambio, ignora este mensaje.</p>"
        }.ToMessageBody();

        using var client = new SmtpClient();
        var security = _options.UseSslOnConnect
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        await client.ConnectAsync(_options.Host, _options.Port, security, cancellationToken);
        if (!string.IsNullOrWhiteSpace(_options.UserName))
        {
            await client.AuthenticateAsync(_options.UserName, _options.Password ?? string.Empty, cancellationToken);
        }

        await client.SendAsync(FormatOptions.Default, new SendRequest(message), cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
