using System.Net;
using Microsoft.Extensions.Logging;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Common.Interfaces.Services;
using Perdios.Application.Contact.Dtos;
using Perdios.Application.SiteSettings;
using Perdios.Domain.Entities;

namespace Perdios.Application.Public;

/// <summary>
/// Stores every submission first — the visitor-facing outcome never
/// depends on email working. Notification is opt-in and best-effort: only
/// attempted when the "Contact.NotifyEmail" site setting is configured,
/// and a failed send is logged, never surfaced to the anonymous caller.
/// </summary>
public sealed class PublicContactService : IPublicContactService
{
    private const string NotifyEmailSettingKey = "Contact.NotifyEmail";

    private readonly IContactMessageRepository _contactMessageRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISiteSettingService _siteSettingService;
    private readonly IEmailService _emailService;
    private readonly ILogger<PublicContactService> _logger;

    public PublicContactService(
        IContactMessageRepository contactMessageRepository,
        IUnitOfWork unitOfWork,
        ISiteSettingService siteSettingService,
        IEmailService emailService,
        ILogger<PublicContactService> logger)
    {
        _contactMessageRepository = contactMessageRepository;
        _unitOfWork = unitOfWork;
        _siteSettingService = siteSettingService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task SubmitAsync(SubmitContactMessageRequestDto request, CancellationToken cancellationToken = default)
    {
        var message = new ContactMessage
        {
            Name = request.Name,
            Email = request.Email,
            Message = request.Message
        };

        await _contactMessageRepository.AddAsync(message, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await TryNotifyAsync(message, cancellationToken);
    }

    private async Task TryNotifyAsync(ContactMessage message, CancellationToken cancellationToken)
    {
        var notifySetting = await _siteSettingService.GetByKeyAsync(NotifyEmailSettingKey, cancellationToken);
        if (string.IsNullOrWhiteSpace(notifySetting?.Value))
            return;

        try
        {
            var htmlBody =
                $"<p><strong>From:</strong> {WebUtility.HtmlEncode(message.Name)} ({WebUtility.HtmlEncode(message.Email)})</p>" +
                $"<p>{WebUtility.HtmlEncode(message.Message).Replace("\n", "<br/>")}</p>";

            await _emailService.SendAsync(
                notifySetting.Value,
                $"New contact message from {message.Name}",
                htmlBody,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send contact-message notification email.");
        }
    }
}
