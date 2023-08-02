namespace Light.Easy.Domain.Common
{
    public static class EasyClaimTypes
    {
        public static string Base = "http://schemas.otelo.de/claims";

        public static class Profile
        {
            public static string Base = $"{EasyClaimTypes.Base}/profile";

            public static class STS
            {
                public static string Base = $"{Profile.Base}/sts";

                public static string SlidingSessionLifetime = $"{STS.Base}/sliding-session-lifetime";

                public static string RemainingPasswordLifetime = $"{STS.Base}/remaining-password-lifetime";

                public static string UserType = $"{STS.Base}/user-type";
            }
        }

        public static class Dealer
        {
            public static string Base = $"{Profile.Base}/vo";

            public static string RetailerName = $"{Dealer.Base}/retailerName";

            public static string Void = $"{Dealer.Base}/void";

            public static string FnVoid = $"{Dealer.Base}/fnvoid";

            public static string Vpkn = $"{Dealer.Base}/vpkn";

            public static string UnitySalesId = $"{Dealer.Base}/unitySalesId";
        }
    }

    //public static class EasyClaimTypes
    //{
    //    public static string Base = "vf-easy";

    //    public static class RetailerClaims {
    //        public static string Base = $"{EasyClaimTypes.Base}/retailer";

    //        public static string RetailerVoId = $"{RetailerClaims.Base}/voId";

    //        public static string RetailerVpkn = $"{RetailerClaims.Base}/vpkn";

    //        public static string RetailerName = $"{RetailerClaims.Base}/retailerName";
    //    }
    //}
}
