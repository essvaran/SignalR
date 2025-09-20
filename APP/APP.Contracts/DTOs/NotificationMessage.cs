using APP.Contracts.ENUMs;

namespace APP.Contracts.DTOs
{
    public record NotificationMessage(
    string Id,
    string UserId,
    string Title,
    string Body,
    NotificationSeverity Severity,
    DateTimeOffset Timestamp,
    bool IsRead = false);
}
