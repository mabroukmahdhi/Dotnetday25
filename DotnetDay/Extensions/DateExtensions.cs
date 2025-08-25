// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;

namespace DotnetDay.Extensions
{
    public static class DateExtensions
    {
        public static string GetTimeAgo(this DateTimeOffset date)
        {
            var ts = DateTimeOffset.UtcNow - date;

            if (ts.TotalSeconds < 60)
                return $"{ts.Seconds} second{(ts.Seconds == 1 ? "" : "s")} ago";

            if (ts.TotalMinutes < 60)
                return $"{ts.Minutes} minute{(ts.Minutes == 1 ? "" : "s")} ago";

            if (ts.TotalHours < 24)
                return $"{ts.Hours} hour{(ts.Hours == 1 ? "" : "s")} ago";

            if (ts.TotalDays < 7)
                return $"{ts.Days} day{(ts.Days == 1 ? "" : "s")} ago";

            if (ts.TotalDays < 30)
            {
                int weeks = (int)(ts.TotalDays / 7);
                return $"{weeks} week{(weeks == 1 ? "" : "s")} ago";
            }

            if (ts.TotalDays < 365)
            {
                int months = (int)(ts.TotalDays / 30);
                return $"{months} month{(months == 1 ? "" : "s")} ago";
            }

            int years = (int)(ts.TotalDays / 365);
            return $"{years} year{(years == 1 ? "" : "s")} ago";
        }

        public static bool IsLessThanWeek(this DateTimeOffset date) =>
            (DateTimeOffset.UtcNow - date).TotalDays < 7;
    }
}
