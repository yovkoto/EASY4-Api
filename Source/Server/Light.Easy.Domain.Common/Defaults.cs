namespace Light.Easy.Domain.Common
{
    using System;

    public static class Defaults
    {
        /// <summary>
        /// yyyy-MM-dd.
        /// </summary>
        public const string DefaultDateFormatIso = "yyyy-MM-dd";

        public const string WarningLogMissing = "!!!No Log!!!";

        /// <summary>
        /// yyyyMMdd.
        /// </summary>
        public const string DateTimePlain = "yyyyMMdd";

        public const string DateUI = "dd.MM.yyyy";

        public const string DateTimeUI = "dd.MM.yyyy HH:mm";

        public const string ShittyIso8601 = "yyyyMMddTHHmmss";

        public const string EposOrderDate = "yyMMddHHmm";

        public const string EposOrderDateTime = "yyMMddHHmmss";

        /// <summary>
        /// yyyy-MM-ddTHH:mm:ss.
        /// </summary>
        public const string DefaultDateTimeFormatIso = "yyyy-MM-ddTHH:mm:ss";

        public const string ParesArchiveTimestamp = "yyyy-MM-ddTHHmmss";

        public const string ParesSessionDate = "dd.MM.yyyy HH:mm:ss";

        public const string GigabeamArchiveTimestamp = "yyyyMMdd_HHmmss";

        /// <summary>
        /// yyyyMMddHHmmss.
        /// </summary>
        public const string UniqueDateTime = "yyyyMMddHHmmss";

        public const string UniqueDateTimeDetailed = "yyyyMMddHHmmssfffffff";

        public const string NA = "na";

        public const string EncodingGerman = "ISO-8859-1";

        public const string EposUsernameSeparator = "-";

        public static DateTime FirstDate = new DateTime(1976, 12, 21);

        public static int MaxMessageBusSize = 256000; //  262,144

        /// <summary>
        /// In minutes.
        /// </summary>
        public const int EposRequestTimeout = 3;

        public const string DefaultListSeparator = ";";

        public const string DefaultValueSeparator = ",";

        public const string DefaultKeySeparator = "#";

        public const string DefaultSqlSeparator = ",";

        public const string DefaultKeyValueSeparator = ":";

        public const string DefaultParentSeparator = ".";

        public const string DefaultUrlSeparator = "/";

        public const string DefaultRangeSeparator = "-";

        public const int DefaultCacheLifetime = 30;

        public static string DummyVoid = new string('v', 8);

        /// <summary>
        /// Lifetime of existing customer object inminutes.
        /// </summary>
        public const int CustomerCacheLifetime = 60;

        /// <summary>
        /// Lifetime of customer token object inminutes.
        /// </summary>
        public const int TokenCacheLifetime = 60;

        public const string Male = "Herr";
        public const string Female = "Frau";

        public const string DefaultPassword = "<!--whatever--!>";

        public const string TanSm = "211276";

        public const int PasswordLifeTime = 30;

        public const string NULL = "{null}";

        public const int TrueInt = 1;

        public const int FalseInt = 0;

        /// <summary>
        /// Fraud Constants.
        /// </summary>
        public const int DefaultFraudNumber = 2000;

        public static System.Text.Encoding DefaultEncoding => System.Text.Encoding.UTF8;
    }
}
