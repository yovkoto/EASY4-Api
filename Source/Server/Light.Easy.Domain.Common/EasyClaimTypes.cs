namespace Light.Easy.Domain.Common
{
    public static class EasyClaimTypes
    {
        public static string Base = "vf-easy";

        public static class RetailerClaims {
            public static string Base = $"{EasyClaimTypes.Base}/retailer";

            public static string RetailerVoId = $"{RetailerClaims.Base}/voId";

            public static string RetailerVpkn = $"{RetailerClaims.Base}/vpkn";

            public static string RetailerName = $"{RetailerClaims.Base}/retailerName";
        }
    }
}
