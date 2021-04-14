namespace Light.Easy.Cache.Redis
{
    public static class CacheExtensions
    {
        public static string GlobalClean(this string brandName)
            => $"{brandName}:global:*";
    }
}