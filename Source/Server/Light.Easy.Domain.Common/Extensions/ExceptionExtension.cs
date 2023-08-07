namespace Light.Easy.Domain.Common.Extensions
{
    using System;

    public static class ExceptionExtension
    {
        public static string ToDetailedString(this Exception ex)
        {
            string s = string.Empty;

            var e = ex;

            int i = 0;

            while (e != null)
            {
                s += "[" + i.ToString() + "]:" + e.Message + " Stack=>" + e.StackTrace + "\n";

                i++;

                e = e.InnerException;
            }

            return s;
        }
    }
}
