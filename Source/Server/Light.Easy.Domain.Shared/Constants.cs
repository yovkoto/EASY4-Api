namespace Light.Easy.Domain.Shared
{
    public static class Constants
    {
        public static class Units
        {
            public static string CurrencyUnit => "€";
        }

        public static class Format
        {
            public static string DateISO => "yyyy-MM-dd";
        }

        public class ErrorCodes
        {
            public static class Internal
            {
                public static string UnknownError = "0x00001";
                public static string UnknownResponseError = "0x00002";
            }
        }
    }
}
