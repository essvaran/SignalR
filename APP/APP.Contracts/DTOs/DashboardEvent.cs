namespace APP.Contracts.DTOs
{
    public record   DashboardEvent(
    string Id,
    string Topic,
    string Summary,
    DateTimeOffset Timestamp,
    object? Payload = null);
}
