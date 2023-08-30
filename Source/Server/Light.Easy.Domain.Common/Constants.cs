namespace Light.Easy.Domain.Common
{
    using System.Collections.Generic;

    public static class Constants
    {
        public static class SalutationDe
        {
            public static string Mr = "Herr";

            public static string Mrs = "Frau";

            public static string Firma = "Firma";
        }

        public static class ConfigurationProperties
        {
            public static string DefaultFirstname = "defaultFirstname";
            public static string DefaultSurname = "defaultSurname";
            public static string DefaultTariff = "defaultTariff";
        }

        public static class Units
        {
            public static string CurrencyUnit => "€";
        }

        public static class Security
        {
            public const string XToken = "X-Token";

            public const string Authorization = "Authorization";

            public const string Bearer = "Bearer";

            public static string XChecksum = "X-Checksum";

            public static string Token = "Authorization";

            public static string EasyContext = "x-easy-context";

            // TODO make dynamic from appsettings.json etc
            public static string JwtKey = "75a42393a415008698a2e892976814b23687529ae4b1c2aa7bb2dd06ac9625abcaf8829af8061076498b70bf77be99f0f09a5dbed85c74474b488f0fc15a98b6f63944804eecd08ca301de39cb7922f81cd4ecc93909ba5e3dd716e0c43362aa71461e1953444bf4ecdc6ca54bc9bd4431399ab59d8c54c16d27d5b5f43ae849";
        }

        public static class ErrorCodes
        {
            public static class Internal
            {
                public static string UnknownError = "0x0000001";
                public static string UnknownApiError = "0x0000002";
                public static string UnknownResponseError = "0x0000003";
                public static string ValidationError = "0x0000004";
                public static string ApiError = "0x1000";

                public static string GatewayNotAccessible = "0x0000101";
                public static string EpmNotAccessible = "0x0000102";

                public static string AuthorizationNoContext = "0x0000004-401";
                public static string AuthorizationTokenError = "0x0000005-401";
                public static string DatabaseError = "0x0000006-500";
                public static string EntityNotFound = "0x0000006-404";

                public static string InvalidUsername = "0x0000007-500";
                public static string NotImplemented = "0x0000008-400";
                public static string InvalidTel = "0x0000009-500";
                public static string ContainerApiNotConfigured = "0x0000010-500";

                public static class Database
                {
                    public static string ManualUpdateAccountProps = "0x0100001";
                }
            }

            public static class User
            {
                public static string InvalidFile = "17x0000008-400";
            }

            public static class App
            {
                public const string CustomerProductMissing = "Ex200019";
            }

            public static class Brand
            {
                public static string RetailerIdMissing = "1x0000001";

                public static string EpmProductsMissing = "1x0000100";
            }

            public static class Parser
            {
                public static string GeneralParserError = "1x7369142y";
            }

            public static class Container
            {
                public static class Osf
                {
                    public static string OsfLoadBasket = "7x0600001-500";
                    public static string OsfLoadPCatProduct = "7x0600002-500";
                    public static string OsfMapsNull = "7x0600003-500";
                    public static string OsfUnsupportedDocument = "7x0600004-400";
                    public static string OsfCacheProblem = "7x0600005-500";
                    public static string OsfEmptyData = "7x0600006-500";
                    public static string OsfAuthorizeProblems = "7x0600007-500";
                    public static string OsfNullResponse = "7x0600008-500";
                    public static string OsfInstallbaseCustomerSearchProblem = "7x0600009-500";
                    public static string OsfGigakombiEligibilityProblem = "7x0600010-500";
                    public static string OsfPcatBlobFileMissing = "7x0600011-500";
                    public static string OsfPcatVerBlobFileMissing = "7x0600012-500";
                    public static string OsfContractSummaryConfirmationMissing = "7x0600013-400";
                    public static string OsfContractSummaryNotFoundInDb = "7x0600020-400";

                    public static string OsfCustomerSearchFailed = "7x0600014-500";
                    public static string OsfInstalledBaseFailed = "7x0600015-500";
                    public static string OsfInvalidCallback = "7x0600016-400";
                    public static string OsfKeyMissing = "7x0600017-500";
                    public static string OsfPcatValue = "7x0600018-400";

                    public static string OsfPropertyMapFailed = "7x0600019-500";

                    public static string OsfMissingCustomerId = "7x0600020-400";

                    public static string OsfParentMissing = "7x0600021-400";
                    public static string OsfArticleMissing = "7x0600022-400";
                    public static string OsfInstalledbaseNoProduct = "7x0600023-500";
                    public static string OsfPcatNoProduct = "7x0600024-500";
                    public static string OsfCustomerSearchNotFound = "7x0600025-404";

                    public static string OsfSearchInEmptyInventory = "7x0600026-500";
                    public static string OsfBasketProductNull = "7x0600027-500";
                    public static string OsfConditionalMapMissingSource = "7x0600028-500";

                    public static string OsfSourceNotFoundInPCAT = "7x0600029-500";
                    public static string OsfMinRunitimeMissingInPCAT = "7x0600030-500";
                }

                public static class DigitalSign
                {
                    public static string MissingTags = "7x1600001-500";
                    public static string BrandNotImplemented = "7x1600002-500";
                    public static string MissingCustomer = "7x1600003-500";
                    public static string MissingContract = "7x1600004-500";
                }

                public static class Tivano
                {
                }

                public static class Maps
                {
                    public static string MapsValidateAddressFailed = "7x0800003-400";
                }

                public static class Cable
                {
                    public static string CableValidateAddressFailed = "7x0400003-400";

                    ///<summary>
                    ///in the old easy3 system is -> "Ex100010";
                    /// </summary>
                    public static string ServiceAddressProductMissing = "7x0400004-400";

                    public static string UnitySalesIdMissingOrWrong = "7x0400005-500";

                    public static string CacheError = "7x0400006-500";

                    public static string MissingAddressId = "7x0400007-500";
                }

                public static class Otelo
                {
                    public static string OteloInvalidMarket = "7x0300001-400";
                    public static string OteloInvalidIdentDate = "7x0300002-400";
                    public static string OteloValidateAddressFailed = "7x0300003-400";
                    public static string OteloAddressBlacklisted = "7x0300004-400";
                }

                public static class Epm
                {
                    public static string InvalidCreditDebitType = "7x0100001-400";
                    public static string LoadBasketFailed = "7x0100001-500";
                    public static string EpmKeyMissing = "7x0100002-500";
                    public static string GetTypesFailed = "7x0100003-500";
                }

                public static class Gateway
                {
                    public static string SingleSmsAllowed = "7x0500001-400";
                    public static string InvalidBridgeType = "7x0500002-400";
                    public static string InvalidAddressValidator = "7x0500003-400";
                }

                public static class Am
                {
                    public static string UserNotFound = "7x0900001-404";
                    public static string PasswordWrong = "7x0900002-400";
                    public static string UserforTanNotFound = "7x0900003-404";
                    public static string TanLifetime = "7x0900004-400";
                    public static string TanWrong = "7x0900005-400";
                    public static string UserStatusError = "7x0900006-401";
                    public static string UserBlockedPassword = "7x0900007-401";
                    public static string UserBlockedTan = "7x0900008-401";
                    public static string UserBlockedFraud = "7x0900009-401";
                    public static string SessionKeyMissing = "7x0900010-400";
                    public static string SessionNotFound = "7x0900011-400";
                    public static string NoRolesAssigned = "7x0900012-401";
                    public static string AddUserForbidden = "7x0900013-401";
                    public static string AddAccountForbidden = "7x0900014-401";
                    public static string KeyNotProvided = "7x0900015-400";
                    public static string AccountNotFound = "7x0900016-404";
                    public static string PasswordIsRepeated = "7x0900017-400";
                    public static string PasswordsDoNotMatch = "7x0900018-400";
                    public static string ChangePasswordForbidden = "7x0900019-403";
                    public static string ModifyUsersInVoidForbidden = "7x0900020-403";
                    public static string ModelNotProvided = "7x0900021-400";
                    public static string DetailsMissing = "7x0900022-400";
                    public static string ActivationMailFailed = "7x0900023-500";
                    public static string SuperUserActionsForbidden = "7x0900024-403";
                    public static string OldPasswordMissmatch = "7x0900025-400";
                    public static string PasswordEmpty = "7x0900026-400";
                    public static string ControllerIdMissing = "7x0900027-400";
                    public static string VoidNotValid = "7x0900028-400";
                    public static string ManagerNotSet = "7x0900029-400";
                    public static string UsernameExists = "7x0900030-400";
                    public static string RolesNotSet = "7x0900031-400";
                    public static string VoidDoesNotExists = "7x0900032-400";
                    public static string IpNotFound = "7x0900033-404";
                    public static string AccessTokenNotFound = "7x0900034-404";
                    public static string UserSubstitutionNotFound = "7x0900035-404";
                    public static string EVAlogMailFailed = "7x0900036-500";
                    public static string AccountDetailsNotFound = "7x0900037-404";
                    public static string AccessTokenNotProvidedInRequest = "7x0900038-400";
                    public static string AccessTokenIsNotValid = "7x0900039-400";
                    public static string ApplicationTypeNotFound = "7x0900040-404";
                    public static string FilterValueNotFound = "7x0900041-404";
                    public static string UserDoesNotMatchIp = "7x0900042-400";
                    public static string AppTypeDoesNotMatchIp = "7x0900043-400";
                    public static string PortalNotInWorkingHours = "7x0900044-403";
                    public static string RuleIdNotFound = "7x0900045-404";
                }
            }

            public static class Customer
            {
                public static string AuthTokenFailed = "4x0000001-401";
                public static string CustomerTokenNotProvided = "4x0000002-500";
                public static string AtuhTokenExpired = "4x0000003-401";
                public static string CustomerBooked = "4x0000004-500";
                public static string CustomerBookable = "4x0000005-500";
                public static string PasswordEmpty = "4x0000006-400";
            }

            public static class Booking
            {
                public static string InitiateFailed = "5x0000001";
                public static string DocumentFailed = "5x0000002";
                public static string DocumentOrder = "5x0000003";
                public static string ConfirmFailed = "5x0000004";
                public static string OptionMissingEpm = "5x0000004-400";
                public static string InvalidLigType = "5x0000005-400";
                public static string InvalidOrderType = "5x0000006-400";
                public static string OrderNotExist = "5x0000007-404";
                public static string ProcessNotExist = "5x0000008-404";
                public static string OrderKeyIndexError = "5x0000009-500";
            }

            public static class Storage
            {
                public static string SaveFailed = "6x0000001";
                public static string GetFailed = "6x0000001";
            }

            public static class Security
            {
                public static string IpRulesValidation = "7x0000001-403";
                public static string VoidAccessError = "7x0000002-403";
                public static string SelfAccessError = "7x0000003-403";
            }

            public static class Database
            {
                public static string ConnectionFailed = "2x0000001";
                public static string InsertFailed = "2x0000002";
                public static string UpdateFailed = "2x0000003";
                public static string DeleteFailed = "2x0000004";
                public static string NotFound = "2x0000005";
                public static string DataMissmatch = "2x0000006";
                public static string AddFailed = "2x0000007";
            }

            public static class PdfSigner
            {
                public static string InitialCallToRegisterPdfForSigningFailed = "9x0000001-400";
                public static string DownloadCallPdfForSigningFailed = "9x0000002-400";
            }

            public static class Shop
            {
                public static string KeyNotProvided = "8x0000001-400";
                public static string OrderNotFound = "8x0000002-404";
                public static string ProductNotFound = "8x0000003-404";
                public static string VoidNotProvided = "8x0000004-404";
            }

            public static class Mongo
            {
                public static string ServerUnavailable = "10x0000001-500";
                public static string CollectionNotFound = "10x0000002-404";
                public static string EntityNotFound = "10x0000003-404";
            }
        }

        public static class Mvc
        {
            public const string Model = "model";
        }

        public static class Properties
        {
            public const string Msisdn = "msisdn";

            public const string Username = "username";

            public const string Password = "password";

            public const string Void = "void";

            public const string User = "user";

            public const string No = "no";

            public const string Error = "error";

            public const string ErrorU = "Error";
        }

        public static class BrandKeys
        {
            public const string Vodafone = "vf";
            public const string VodafoneBusiness = "vfb";
            public const string Otelo = "otelo";
            public const string Cable = "kabel";
            public const string Tivano = "tivano";
            public const string Dsl = "dsl";
            public const string Unity = "unity";
            public const string Multi = "multi";

            public static List<string> All
            {
                get
                {
                    return new List<string>()
                    {
                        BrandKeys.Vodafone, BrandKeys.Otelo, BrandKeys.Cable, BrandKeys.Dsl, BrandKeys.Unity
                    };
                }
            }
        }

        public static class Brands
        {
            public const string UnityMediaKey = "UME";
        }

        public static class CatKeys
        {
            public const string Vodafone = "vf";
            public const string Otelo = "otelo";
            public const string Tv = "tv";
            public const string Internet = "fn";
        }

        public static class Containers
        {
            public static string Store => "store";

            public static string Booking => "booking";

            public static string EPM => "epm";

            public static string AM => "am";

            public static string OSF => "osf";

            public static string Gateway => "gateway";

            public static string Log => "log";

            public static string TesterMvc => "testerMvc";

            public static string Cable => "cable";

            public static string Easy3 => "easy3";
        }

        public static class InterfaceKeys
        {
            public static string ApiBrand = "apiBrand";
            public static string ApiBridge = "apiBridge";
            public static string ApiBridgeSms = "apiBridgeSms";
            public static string ApiBridgeMail = "apiBridgeMail";

            public static string RemoteJournal = "remoteJournal";
            public static string EVAEndpoint = "EVAEndpoint";
            public static string AMBase = "AMBase";
            public static string Easy3Provis = "Easy3Provis";
        }

        public static class HttpContentType
        {
            public static string ApplicationJson = "application/json";

            public static string ApplicationFormUrlEncoded = "application/x-www-form-urlencoded";

            public static string ApplicationPdf = "application/pdf";
            public static string ApplicationPdfUTF = "application/pdf; charset=UTF-8";

            public static string ApplicationXML = "application/xml";

            public static string ApplicationCsv = "application/csv";

            public static string ImageJpeg = "image/jpeg";
        }

        public static class HttpHeaders
        {
            public static string Authorization = "Authorization";

            public static string ReadHeaderCrashed = "InvalidHeader";

            public static string XTransaction = "X-Transaction-ID";

            public static string CorrelationId = "x-correlation-id";

            public static string ContentType = "Content-Type";

            public static string Accept = "Accept";

            public static string UserAgent = "User-Agent";
        }

        public static class AuthTypes
        {
            public static string Bearer = "Bearer";
            public static string Basic = "Basic";
        }

        public static class Otelo
        {
            public static class Markets
            {
                public static string Credit = "PUC";
                public static string Debit = "PUA";
            }
        }

        public static class Links
        {
            public static string Prod = "www.vf-easy.de";
        }

        public static class EmailSubjects
        {
            public static string Welcome = "Ihre VF-EASY Händlerportal Aktivierung";
        }

        public static class TemplateNames
        {
            public static string Welcome = "Welcome";
            public static string ResetPassword = "ResetPassword";
            public static string Raw = "Raw";
        }

        public static class Strings
        {
            public static string Mock = "mock";
        }

        public static class ApplicationTypes
        {
            public static string ContractManager = "ContractManager";

            public static Dictionary<string, string> Keys = new Dictionary<string, string>
            {
                { ContractManager, "cm" },
            };
        }

        public static class General
        {
            public static string NA = "k.A.";

            public const string EasyPortal = "EasyPortal";
        }
    }
}
