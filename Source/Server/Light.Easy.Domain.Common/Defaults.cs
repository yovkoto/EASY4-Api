namespace Light.Easy.Domain.Common
{
    public static class Defaults
    {
        /// <summary>
        /// yyyy-MM-dd
        /// </summary>
        public static string DefaultDateFormatIso = "yyyy-MM-dd";

        public const string WarningLogMissing = "!!!No Log!!!";

        /// <summary>
        /// yyyyMMdd
        /// </summary>
        public const string DateTimePlain = "yyyyMMdd";

        public const string ShittyIso8601 = "yyyyMMddTHHmmss";

        public const string EposOrderDate = "yyMMddHHmm";

        public const string EposOrderDateTime = "yyMMddHHmmss";

        /// <summary>
        /// yyyy-MM-ddTHH:mm:ss
        /// </summary>
        public static string DefaultDateTimeFormatIso = "yyyy-MM-ddTHH:mm:ss";

        public static string ParesArchiveTimestamp = "yyyy-MM-ddTHHmmss";

        public static string ParesSessionDate = "dd.MM.yyyy HH:mm:ss";

        /// <summary>
        /// yyyyMMddHHmmss
        /// </summary>
        public static string UniqueDateTime = "yyyyMMddHHmmss";

        public static string NA = "na";

        public const string EncodingGerman = "ISO-8859-1";

        public const string EposUsernameSeparator = "-";

        /// <summary>
        /// In minutes.
        /// </summary>
        public const int EposRequestTimeout = 3;

        /// <summary>
        /// ;
        /// </summary>
        public static string DefaultListSeparator = ";";

        public static string DefaultValueSeparator = ",";

        public static string DefaultKeySeparator = "#";

        public static string DefaultSqlSeparator = ",";

        public static string DefaultParentSeparator = ".";

        public static string DefaultUrlSeparator = "/";

        public static string DefaultRangeSeparator = "-";

        public static int DefaultCacheLifetime = 30;

        public static string DummyVoid = new string('v', 8);

        /// <summary>
        /// Lifetime of existing customer object inminutes.
        /// </summary>
        public static int CustomerCacheLifetime = 60;

        public static string Male = "Herr";
        public static string Female = "Frau";

        public static string DefaultPassword = "<!--whatever--!>";

        public static string TanSm = "211276";

        public static readonly int PASSWORD_LIFETIME = 30;

        public static readonly string NULL = "{null}";

        public static readonly int TrueInt = 1;

        public static readonly int FalseInt = 0;

        public static readonly System.Text.Encoding DefaultEncoding = System.Text.Encoding.UTF8;

        /// <summary>
        /// Fraud Constants
        /// </summary>
        public const int DefaultFraudNumber = 2000;
    }
}
