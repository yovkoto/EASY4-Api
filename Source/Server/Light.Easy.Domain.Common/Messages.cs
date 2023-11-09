namespace Light.Easy.Domain.Common
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Text;

    public static class Messages
    {
        public static class Log
        {
            public static string GetActivity(string additional)
            {
                return $"Activity [{Assembly.GetExecutingAssembly().GetName()}] - {additional}]";
            }
        }
    }
}
