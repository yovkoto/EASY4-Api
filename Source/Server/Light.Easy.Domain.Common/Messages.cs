namespace Light.Easy.Domain.Common
{
    using System.Reflection;

    public static class Messages
    {
        public static class Log
        {
            public static string GetActivity(string additional)
            {
                return $"Activity [{Assembly.GetExecutingAssembly().GetName()}] - {additional}]";
            }
        }

        public static class Database
        {
            public static string CollectionNotFound = "Collection was not found";
        }
    }
}
