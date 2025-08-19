namespace Light.Easy.Domain.Common
{
    using System.Collections.Generic;

    public static class Roles
    {
        // public const string Hotline = "Hotline";
        // public const string BackOffice = "Backoffice";
        // public const string ShopAdministrator = "ShopAdministrator";
        public const string PortalAdministrator = "PortalAdministrator";
        public const string ShopManager = "XTND_ShopManager";
        public const string OrderManager = "Auftragsmanager";
        public const string CancellationManager = "Stornofreigabe";
        public const string UserManager = "XTND_Nutzerverwaltung";
        public const string ProductOrder = "XTND_Produktbestellung";
        public const string TemoShopManager = "XTND_TemoShopManager";

        public const string E3User = "E3_User";
        public const string VBtool = "VBtool";

        public const string DsArchive = "DsArchive";

        public static List<string> SelectableRoles = new List<string>
        {
            UserManager, E3User, ProductOrder, TemoShopManager, Temo.Dealer
        };

        public static class Temo
        {
            public const string Dealer = "TemoDealer";
            public const string Callcenter = "TemoCallcenter";
            public const string BackOffice = "TemoBackOffice";
        }

        public static class Application
        {
            public const string Des = "app_des";
        }

        public static class Admin
        {
            public const string EasyCustomerLogin = "Easy_Customer_Login";
        }

        public static class Bridge
        {
            public const string SmsSender = "SmsSender";
        }

        public static class VB
        {
            public const string BA = "VBTool_BrandAdministration";
        }

        public static class BO
        {
            public const string FM = "FraudMgmt";
        }

        public static class Positions
        {
            public const string Hl = "Hotline";
            public const string Hal = "Hauptabteilungsleiter";
            public const string Kam = "KeyAccountManager";
            public const string Bo = "Backoffice";
            public const string Vl = "Vertriebsleiter";
            public const string Vb = "Vertriebsbeauftragter";
            public const string Nl = "Niederlassungsleiter";
            public const string Ns = "Niederlassungssupport";
        }
    }
}
