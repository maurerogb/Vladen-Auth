using VladenAuth.Models;

namespace VladenAuth.Services;

public interface IEmailService
{
    Task SendAsync(EmailRequest request, CancellationToken cancellationToken = default);
    Task SendAsync(IEnumerable<EmailRequest> requests, CancellationToken cancellationToken = default);
}
