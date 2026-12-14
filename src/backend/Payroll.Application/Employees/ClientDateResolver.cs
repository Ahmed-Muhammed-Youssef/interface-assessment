namespace Payroll.Application.Employees;

internal static class ClientDateResolver
{
    public static DateOnly ResolveToday(string? timeZoneId, TimeProvider? timeProvider = null)
    {
        var utcNow = (timeProvider ?? TimeProvider.System).GetUtcNow();

        if (!string.IsNullOrWhiteSpace(timeZoneId) &&
            TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId.Trim(), out var timeZone))
        {
            var localTime = TimeZoneInfo.ConvertTime(utcNow, timeZone);
            return DateOnly.FromDateTime(localTime.DateTime);
        }

        return DateOnly.FromDateTime(utcNow.UtcDateTime);
    }
}
