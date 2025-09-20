namespace APP.Domain.Models
{
    public record NewRecordCreated(string Id, string Type, string? UserId, DateTimeOffset Timestamp);
}
