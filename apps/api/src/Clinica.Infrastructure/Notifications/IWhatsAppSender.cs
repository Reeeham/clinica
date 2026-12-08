namespace Clinica.Infrastructure.Notifications;

public interface IWhatsAppSender
{
    Task<WhatsAppResult> SendAsync(string toPhone, string message, CancellationToken ct = default);
}

public record WhatsAppResult(bool Success, string? Error = null, string? MessageId = null);
