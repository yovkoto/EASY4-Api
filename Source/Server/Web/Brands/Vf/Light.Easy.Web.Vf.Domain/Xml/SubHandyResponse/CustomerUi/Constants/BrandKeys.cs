namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants
{
    using System.Collections.Generic;

    public static class BrandKeys
    {
        public static string Vodafone = "vf";
        public static string VodafoneBusiness = "vfb";
        public static string VodafoneFN = "vfFn";
        public static string VodafoneINTAccess = "vfINT";
        public static string Otelo = "otelo";
        public static string Kabel = "kabel";
        public static string DSL = "dsl";
        public static string Unity = "unity";
        public static string NoBrand = "NoBrand";
        public static string Tivano = "tivano";
        public static string Fibre = "fibre";

        public static List<string> All => new List<string>() {
                    Vodafone,
                    VodafoneBusiness,
                    Otelo,
                    Kabel,
                    DSL,
                    Tivano
                };
    }
}
