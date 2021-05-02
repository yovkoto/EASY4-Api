namespace Light.Easy.Cache.Redis
{
    public static class CacheExtensions
    {
        public readonly static string Key = "global";

        public static string GlobalCleanPattern(this string brandName)
            => $"{brandName}:{Key}*";

        public static string GlobalClean(this string brandName)
            => $"{brandName}:{Key}";
    }
}