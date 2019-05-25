using System;

namespace Api.Authentication.Extensions
{
    public static class TimeExtensions
    {
        public static DateTime? UnixTimeToDateTime(this long unixTime)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc)
                .AddSeconds(unixTime);
        }

        public static long DateTimeToUnixTime(this DateTime dateTime)
        {
            return (long)dateTime
                .Subtract(new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc))
                .TotalSeconds;
        }
    }
}