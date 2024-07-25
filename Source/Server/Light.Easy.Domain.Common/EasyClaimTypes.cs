namespace Light.Easy.Domain.Common
{
    public static class EasyClaimTypes
    {
        public static string Base = "http://schemas.otelo.de/claims";

        public static class Profile
        {
            public static string Base => $"{EasyClaimTypes.Base}/profile";

            public static class STS
            {
                public static string Base => $"{Profile.Base}/sts";

                public static string SlidingSessionLifetime => $"{STS.Base}/sliding-session-lifetime";

                public static string RemainingPasswordLifetime => $"{STS.Base}/remaining-password-lifetime";

                public static string UserType => $"{STS.Base}/user-type";
            }
        }

        public static class Dealer
        {
            public static string Base => $"{Profile.Base}/vo";

            public static string RetailerName => $"{Dealer.Base}/retailerName";

            public static string Void => $"{Dealer.Base}/void";

            public static string FnVoid => $"{Dealer.Base}/fnvoid";

            public static string Vpkn => $"{Dealer.Base}/vpkn";

            public static string FraudRules => $"{Dealer.Base}/fraudRules";

            public static string ConfigRules => $"{Dealer.Base}/configRules";

            public static string UnitySalesId => $"{Dealer.Base}/unitySalesId";

            public static string Firstname => $"{Dealer.Base}/employee/firstname";

            public static string Surname => $"{Dealer.Base}/employee/surname";

            public static string Username => "unique_name";
        }
    }
}
