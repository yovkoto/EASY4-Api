namespace Light.Easy.Domain.Common
{
    using System.Reflection;

    public static class Messages
    {
        public static class Log
        {
            /// <summary>
            /// Dummy logger for masstransit activity logging.
            /// </summary>
            /// <param name="additional">Info.</param>
            /// <returns>Formated string {Activity.Type} - {additional}.</returns>
            public static string GetActivity(string additional)
            {
                return $"Activity [{Assembly.GetExecutingAssembly().GetName()}] - {additional}]";
            }
        }

        public static class Main
        {
            public static readonly string Confirmed = "confirmed";
            public static readonly string Initiated = "initiated";
        }

        public static class Database
        {
            public static string CollectionNotFound = "Collection was not found";
        }
    }
}
