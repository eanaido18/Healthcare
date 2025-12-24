namespace Healthcare.Helpers
{
    public static class TimeZoneHelper
    {
        public static DateTime ToUtc(DateTime local, string tz)
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(tz);
            return TimeZoneInfo.ConvertTimeToUtc(local, zone);
        }

        public static DateTime FromUtc(DateTime utc, string tz)
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(tz);
            return TimeZoneInfo.ConvertTimeFromUtc(utc, zone);
        }
    }
}
