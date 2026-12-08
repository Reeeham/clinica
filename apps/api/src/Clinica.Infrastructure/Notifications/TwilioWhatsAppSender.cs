using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Clinica.Infrastructure.Notifications;

/// <summary>
/// Sends WhatsApp messages via the Twilio WhatsApp API.
/// Falls back to a no-op log sender when credentials are not configured (dev mode).
/// </summary>
public class TwilioWhatsAppSender : IWhatsAppSender
{
    private readonly HttpClient _http;
    private readonly string _accountSid;
    private readonly string _authToken;
    private readonly string _fromNumber;
    private readonly bool _configured;
    private readonly ILogger<TwilioWhatsAppSender> _logger;

    public TwilioWhatsAppSender(IConfiguration config, ILogger<TwilioWhatsAppSender> logger)
    {
        _accountSid = config["WhatsApp:AccountSid"] ?? "";
        _authToken = config["WhatsApp:AuthToken"] ?? "";
        _fromNumber = config["WhatsApp:FromNumber"] ?? "";
        _configured = !string.IsNullOrEmpty(_accountSid)
                   && !string.IsNullOrEmpty(_authToken)
                   && !string.IsNullOrEmpty(_fromNumber);
        _logger = logger;
        _http = new HttpClient();
    }

    public async Task<WhatsAppResult> SendAsync(string toPhone, string message, CancellationToken ct = default)
    {
        // Normalize phone: strip leading 0, prefix +2 for Egypt
        var normalized = toPhone.Replace(" ", "").Replace("-", "");
        if (normalized.StartsWith("0")) normalized = "+2" + normalized[1..];
        else if (!normalized.StartsWith("+")) normalized = "+" + normalized;

        if (!_configured)
        {
            _logger.LogWarning("WhatsApp not configured. Would send to {Phone}: {Message}", normalized, message);
            return new WhatsAppResult(true, MessageId: "dev-mode");
        }

        var url = $"https://api.twilio.com/2010-04-01/Accounts/{_accountSid}/Messages.json";
        var payload = new List<KeyValuePair<string, string>>
        {
            new("From", _fromNumber),
            new("To", $"whatsapp:{normalized}"),
            new("Body", message),
        };

        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new FormUrlEncodedContent(payload),
        };
        var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_accountSid}:{_authToken}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", auth);

        var response = await _http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Twilio WhatsApp send failed: {Status} {Body}", response.StatusCode, body);
            return new WhatsAppResult(false, Error: $"Twilio error: {response.StatusCode}");
        }

        var doc = JsonDocument.Parse(body);
        var sid = doc.RootElement.TryGetProperty("sid", out var sidProp) ? sidProp.GetString() : null;
        return new WhatsAppResult(true, MessageId: sid);
    }
}
