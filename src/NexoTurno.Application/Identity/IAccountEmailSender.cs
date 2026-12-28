namespace NexoTurno.Application.Identity;

public interface IAccountEmailSender
{
    Task SendPasswordResetLinkAsync(
        string recipientEmail,
        string resetLink,
        CancellationToken cancellationToken = default);
}
