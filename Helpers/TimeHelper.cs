namespace SkillSlot.Helpers;

public static class TimeHelper
{
    private static readonly TimeZoneInfo KyivTimeZone = ResolveKyivTimeZone();

    public static DateTime ToUtc(DateTime localTime)
    {
        var unspecified = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(unspecified, KyivTimeZone);
    }

    public static DateTime ToLocal(DateTime utcTime)
    {
        var utc = DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);
        return TimeZoneInfo.ConvertTimeFromUtc(utc, KyivTimeZone);
    }

    private static TimeZoneInfo ResolveKyivTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/Kyiv");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("FLE Standard Time");
        }
    }
}
