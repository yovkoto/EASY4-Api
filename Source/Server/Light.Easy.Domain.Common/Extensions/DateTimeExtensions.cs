namespace Light.Easy.Domain.Common.Extensions
{
    using System;

    public static class DateTimeExtensions
    {
        /// <summary>
        /// Will create a new DateTime onject.
        /// </summary>
        /// <param name="source">The source for the time part.</param>
        /// <returns>A new object with todayts DATE and the time of target.</returns>
        public static DateTime FromNow(this DateTime source) => new DateTime(
                DateTime.Now.Year,
                DateTime.Now.Month,
                DateTime.Now.Day,
                source.Hour,
                source.Minute,
                source.Second);

        public static int DiffDays(DateTime end, DateTime start) => (int)(end.Date - start.Date).TotalDays;

        public static int GetDailyTimestamp(DateTime date) => (date.Hour * 60 * 60) + (date.Minute * 60) + date.Second;
    }
}
