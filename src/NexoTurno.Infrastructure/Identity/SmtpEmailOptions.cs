namespace NexoTurno.Infrastructure.Identity;

public sealed class SmtpEmailOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool UseSslOnConnect { get; set; }
    public string SenderAddress { get; set; } = string.Empty;
    public string SenderName { get; set; } = "NexoTurno";
    public string? UserName { get; set; }
    public string? Password { get; set; }
}
