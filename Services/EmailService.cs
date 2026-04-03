using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using VladenAuth.Models;

namespace VladenAuth.Services;

public class EmailSettings
{
    public const string SectionName = "Email";

    public required string Host { get; init; }
    public int Port { get; init; } = 587;
    public required string Username { get; init; }
    public required string Password { get; init; }
    public required string FromAddress { get; init; }
    public required string FromName { get; init; }
    public bool UseSsl { get; init; } = false;
}

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(EmailSettings settings, ILogger<EmailService> logger)
    {
        _settings = settings;
        _logger = logger;
    }

    public async Task SendAsync(EmailRequest request, CancellationToken cancellationToken = default)
    {
        var message = BuildMessage(request);
        await SendMessageAsync(message, cancellationToken);
    }

    public async Task SendAsync(IEnumerable<EmailRequest> requests, CancellationToken cancellationToken = default)
    {
        using var client = await CreateConnectedClientAsync(cancellationToken);

        foreach (var request in requests)
        {
            var message = BuildMessage(request);
            await client.SendAsync(message, cancellationToken);
            _logger.LogInformation("Email sent to {Recipient} with subject '{Subject}'", request.To, request.Subject);
        }

        await client.DisconnectAsync(true, cancellationToken);
    }

    private MimeMessage BuildMessage(EmailRequest request)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
        message.To.Add(new MailboxAddress(request.ToName ?? request.To, request.To));
        message.Subject = request.Subject;

        message.Body = new TextPart(request.IsHtml ? MimeKit.Text.TextFormat.Html : MimeKit.Text.TextFormat.Plain)
        {
            Text = request.Body
        };

        return message;
    }

    private async Task SendMessageAsync(MimeMessage message, CancellationToken cancellationToken)
    {
        using var client = await CreateConnectedClientAsync(cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);

        _logger.LogInformation(
            "Email sent to {Recipient} with subject '{Subject}'",
            message.To.ToString(),
            message.Subject);
    }

    private async Task<SmtpClient> CreateConnectedClientAsync(CancellationToken cancellationToken)
    {
        var client = new SmtpClient();

        var secureSocketOptions = _settings.UseSsl
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTlsWhenAvailable;

        await client.ConnectAsync(_settings.Host, _settings.Port, secureSocketOptions, cancellationToken);
        await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);

        return client;
    }
}
