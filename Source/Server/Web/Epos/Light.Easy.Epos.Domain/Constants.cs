namespace Light.Easy.Epos.Domain
{
    public static class Constants
    {
        public const string EposIsPdfHeaderName = "isPdf";
        public const string EposHasErrorHeaderName = "hasError";

        public static class Cache
        {
            public const string EposCheckResponseRunningKey = "epos:CheckResponseRunning";
            public const string EposOrdersHashMap = "epos:OrdersHashMap";
        }
    }
}
