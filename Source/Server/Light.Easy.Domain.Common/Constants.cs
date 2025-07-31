namespace Light.Easy.Domain.Common
{
    using System.Collections.Generic;

    public static class Constants
    {
        public static class SalutationDe
        {
            public const string Mr = "Herr";
            public const string Mrs = "Frau";
            public const string Firma = "Firma";
        }

        public static class ConfigurationProperties
        {
            public const string DefaultFirstname = "defaultFirstname";
            public const string DefaultSurname = "defaultSurname";
            public const string DefaultTariff = "defaultTariff";
        }

        public static class Units
        {
            public const string CurrencyUnit = "€";
        }

        public static class LogEvents
        {
            public const string DS = "ds";

            public const string Booking = "booking";

            public const string BrandApi = "brand-api";

            public const string Api = "api";
        }

        public static class Security
        {
            public const string XToken = "X-Token";
            public const string Authorization = "Authorization";
            public const string Bearer = "Bearer";
            public const string XChecksum = "X-Checksum";
            public const string Token = "Authorization";
            public const string EasyContext = "x-easy-context";
            public const string Basic = "Basic";
            public const string JwtKey = "75a42393a415008698a2e892976814b23687529ae4b1c2aa7bb2dd06ac9625abcaf8829af8061076498b70bf77be99f0f09a5dbed85c74474b488f0fc15a98b6f63944804eecd08ca301de39cb7922f81cd4ecc93909ba5e3dd716e0c43362aa71461e1953444bf4ecdc6ca54bc9bd4431399ab59d8c54c16d27d5b5f43ae849";
            public const string JwtExpiration = "eexp";

            public static class Cors
            {
                public const string CorsPolicyName = "LightDsCorsPolicy";
                public const string CorsAlowedOrigins = "Easy:Cors:AllowedOrigins";
            }
        }

        public static class FileExtension
        {
            public const string Xml = "xml";

            public const string DotXml = ".xml";

            public const string Pdf = "pdf";

            public const string DotPdf = ".pdf";

            public const string Json = "json";

            public const string DotJson = ".json";

            public const string Zip = "zip";

            public const string DotZip = ".zip";
        }

        public static class Connections
        {
            public const string MongoDefault = "MongoDefault";
        }

        public static class Environments
        {
            public const string Production = "Production";
            public const string Test = "Test";
            public const string Staging = "Staging";
            public const string Development = "Development";
            public static string[] ProdStage = new string[] { Production, Staging };
        }

        public static class CacheLifetimes
        {
            public const int CacheOneDayMinutes = 1440; // 60 minutes * 24 (1 day) hours = 1440 minutes
        }

        public static class ErrorCodes
        {
            public static class Internal
            {
                public const string UnknownError = "0x0000001";
                public const string UnknownApiError = "0x0000002";
                public const string UnknownResponseError = "0x0000003";
                public const string ValidationError = "0x0000004-400";
                public const string ApiError = "0x1000";

                public const string GatewayNotAccessible = "0x0000101";
                public const string EpmNotAccessible = "0x0000102";

                public const string AuthorizationNoContext = "0x0000004-401";
                public const string AuthorizationTokenError = "0x0000005-401";
                public const string DatabaseError = "0x0000006-500";
                public const string EntityNotFound = "0x0000006-404";

                public const string InvalidUsername = "0x0000007-500";
                public const string NotImplemented = "0x0000008-400";
                public const string InvalidTel = "0x0000009-500";
                public const string ContainerApiNotConfigured = "0x0000010-500";
                public const string NotSupported = "0x0000011-500";
                public const string AvailabilityFailed = "0x0000012-500";
                public const string EndpointAlreadyRegistered = "0x0000013-500";
                public const string EndpointNotRegistered = "0x0000014-500";
                public const string EmailTemplateNotFound = "0x0000015-500";

                public static class Database
                {
                    public const string ManualUpdateAccountProps = "0x0100001";
                }
            }

            public static class User
            {
                public const string InvalidFile = "17x0000008-400";
            }

            public static class App
            {
                public const string CustomerProductMissing = "99x0000001-500";

                public const string UnsupportedModel = "99x0000002-500";

                public const string NotImplemented = "99x0000003-500";

                public const string UnsupportedType = "99x0000004-500";

                public const string InvalidApiResponse = "99d0000005-{0}";

                public const string UnsupportedEnvironment = "99x0000006-400";

                public const string LogContextMissing = "99x0000007-500";
            }

            public static class Brand
            {
                public const string RetailerIdMissing = "1x0000001";
                public const string EpmProductsMissing = "1x0000100";
                public const string ActionNotAllowedForBrand = "1x0000101";
            }

            public static class Parser
            {
                public const string GeneralParserError = "11x0000000";
                public const string GeneralParserRequestError = "11x0000001";
                public const string EEposRequestTypeInvalid = "11x0000002";
                public const string DslCustomerNotFound = "11x0000003";
                public const string DslCustomerLoginFailed = "11x0000004";
                public const string DslCustomerProductMissing = "11x0000005";
            }

            public static class Container
            {
                public static class Osf
                {
                    public const string OsfLoadBasket = "7x0600001-500";
                    public const string OsfLoadPCatProduct = "7x0600002-500";
                    public const string OsfMapsNull = "7x0600003-500";
                    public const string OsfUnsupportedDocument = "7x0600004-400";
                    public const string OsfCacheProblem = "7x0600005-500";
                    public const string OsfEmptyData = "7x0600006-500";
                    public const string OsfAuthorizeProblems = "7x0600007-500";
                    public const string OsfNullResponse = "7x0600008-500";
                    public const string OsfInstallbaseCustomerSearchProblem = "7x0600009-500";
                    public const string OsfGigakombiEligibilityProblem = "7x0600010-500";
                    public const string OsfPcatBlobFileMissing = "7x0600011-500";
                    public const string OsfPcatVerBlobFileMissing = "7x0600012-500";
                    public const string OsfContractSummaryConfirmationMissing = "7x0600013-400";
                    public const string OsfContractSummaryNotFoundInDb = "7x0600020-400";

                    public const string OsfCustomerSearchFailed = "7x0600014-500";
                    public const string OsfInstalledBaseFailed = "7x0600015-500";
                    public const string OsfInvalidCallback = "7x0600016-400";
                    public const string OsfKeyMissing = "7x0600017-500";
                    public const string OsfPcatValue = "7x0600018-400";

                    public const string OsfPropertyMapFailed = "7x0600019-500";

                    public const string OsfMissingCustomerId = "7x0600020-400";

                    public const string OsfParentMissing = "7x0600021-400";
                    public const string OsfArticleMissing = "7x0600022-400";
                    public const string OsfInstalledbaseNoProduct = "7x0600023-500";
                    public const string OsfPcatNoProduct = "7x0600024-500";
                    public const string OsfCustomerSearchNotFound = "7x0600025-404";

                    public const string OsfSearchInEmptyInventory = "7x0600026-500";
                    public const string OsfBasketProductNull = "7x0600027-500";
                    public const string OsfConditionalMapMissingSource = "7x0600028-500";

                    public const string OsfSourceNotFoundInPCAT = "7x0600029-500";
                    public const string OsfMinRunitimeMissingInPCAT = "7x0600030-500";

                    public const string OsfNbaMongoEntityNotFound = "7x0600031-404";
                    public const string OsfNbaMongoEntityMappingError = "7x0600032-400";
                    public const string BirthdayMissing = "7x0600033-400";
                    public const string SearchLeadRequestError = "7x0600034-400";
                    public const string CreateLeadRequestError = "7x0600035-400";
                    public const string UpdateLeadRequestError = "7x0600036-400";
                    public const string RvnIdMissing = "7x0600037-400";

                    public const string OsfContractSummaryConfirmationNotAllowedOnStage = "7x0600038-403";

                    public const string RemoteCsFailed = "7x0600038-400";
                }

                public static class Ds
                {
                    public const string MissingTags = "7x1600001-500";
                    public const string BrandNotImplemented = "7x1600002-500";
                    public const string MissingCustomer = "7x1600003-500";
                    public const string MissingContract = "7x1600004-500";
                    public const string MissingCreator = "7x1600005-500";
                    public const string UploadFailed = "7x1600006-500";
                    public const string LoadOrderFailed = "7x1600007-500";
                    public const string PdfSignSagaExpired = "7x1600008-500";
                    public const string RemoteArchiveFailed = "7x1600009-{0}";
                    public const string OnFinalOrderNotFound = "7x1600010-404";
                    public const string AlreadyConfirmed = "7x1600011-409";
                    public const string OrderNotFound = "7x1600012-404";
                    public const string ArchiveZipFailed = "7x1600013-500";
                    public const string DsConfigurationError = "7x1600014-500";
                    public const string DSArchiveFileCleaningError = "7x1600015-500";
                    public const string NoArchiveOnStage = "7x1600016-403";
                    public const string CallbackUrlNotResitered = "7x1600017-500";
                    public const string CallbackDataNotAvailable = "7x1600018-500";
                    public const string EposIdEmpty = "7x1600019-500";
                    public const string MissingDocuments = "7x1600020-500";
                    public const string MissingArchive = "7x1600021-500";
                    public const string WrongBrand = "7x1600022-500";
                }

                public static class Tivano
                {
                }

                public static class Dsl
                {
                    public const string UnknwoModel = "7x0300001-400";
                }

                public static class Maps
                {
                    public const string MapsValidateAddressFailed = "7x0800003-400";
                }

                public static class Cable
                {
                    public const string CableValidateAddressFailed = "7x0400003-400";

                    /// <summary>
                    /// In the old easy3 system is -> "Ex100010".
                    /// </summary>
                    public const string ServiceAddressProductMissing = "7x0400004-400";

                    public const string UnitySalesIdMissingOrWrong = "7x0400005-500";

                    public const string CacheError = "7x0400006-500";

                    public const string MissingAddressId = "7x0400007-500";
                }

                public static class Otelo
                {
                    public const string OteloInvalidMarket = "7x0300001-400";
                    public const string OteloInvalidIdentDate = "7x0300002-400";
                    public const string OteloValidateAddressFailed = "7x0300003-400";
                    public const string OteloAddressBlacklisted = "7x0300004-400";
                    public const string TanValidationFailed = "7x0300004-406";
                    public const string CustomerWithSkipFailed = "7x0300005-406";
                }

                public static class Epm
                {
                    public const string InvalidCreditDebitType = "7x0100001-400";
                    public const string LoadBasketFailed = "7x0100001-500";
                    public const string EpmKeyMissing = "7x0100002-500";
                    public const string GetTypesFailed = "7x0100003-500";
                }

                public static class Epos
                {
                    public const string EposModelTypeNotConfigured = "7x1200001-500";
                    public const string EposCacheItemNotFound = "7x1200002-500";
                    public const string EposCacheItemNotLoaded = "7x1200003-500";

                    public const string EposResponseEmpty = "7x1200004-500";
                    public const string MissingClientId = "7x1200005-500";
                    public const string ClientNotFound = "7x1200006-404";
                }

                public static class Gateway
                {
                    public const string SingleSmsAllowed = "7x0500001-400";

                    public const string InvalidBridgeType = "7x0500002-400";
                    public const string InvalidAddressValidator = "7x0500003-400";
                    public const string BridgesIsNull = "7x0500004-400";
                    public const string CustomerLoginIsBlocked = "7x0500005-400";
                }

                public static class Storage
                {
                    public const string Unsoficient = "7x1000001-400";
                }

                public static class Am
                {
                    public const string UserNotFound = "7x0900001-404";
                    public const string PasswordWrong = "7x0900002-400";
                    public const string UserforTanNotFound = "7x0900003-404";
                    public const string TanLifetime = "7x0900004-400";
                    public const string TanWrong = "7x0900005-400";
                    public const string UserStatusError = "7x0900006-401";
                    public const string UserBlockedPassword = "7x0900007-401";
                    public const string UserBlockedTan = "7x0900008-401";
                    public const string UserBlockedFraud = "7x0900009-401";
                    public const string SessionKeyMissing = "7x0900010-400";
                    public const string SessionNotFound = "7x0900011-400";
                    public const string NoRolesAssigned = "7x0900012-401";
                    public const string AddUserForbidden = "7x0900013-401";
                    public const string AddAccountForbidden = "7x0900014-401";
                    public const string KeyNotProvided = "7x0900015-400";
                    public const string AccountNotFound = "7x0900016-404";
                    public const string PasswordIsRepeated = "7x0900017-400";
                    public const string PasswordsDoNotMatch = "7x0900018-400";
                    public const string ChangePasswordForbidden = "7x0900019-403";
                    public const string ModifyUsersInVoidForbidden = "7x0900020-403";
                    public const string ModelNotProvided = "7x0900021-400";
                    public const string DetailsMissing = "7x0900022-400";
                    public const string ActivationMailFailed = "7x0900023-500";
                    public const string SuperUserActionsForbidden = "7x0900024-403";
                    public const string OldPasswordMissmatch = "7x0900025-400";
                    public const string PasswordEmpty = "7x0900026-400";
                    public const string ControllerIdMissing = "7x0900027-400";
                    public const string VoidNotValid = "7x0900028-400";
                    public const string ManagerNotSet = "7x0900029-400";
                    public const string UsernameExists = "7x0900030-400";
                    public const string RolesNotSet = "7x0900031-400";
                    public const string VoidDoesNotExists = "7x0900032-400";
                    public const string IpNotFound = "7x0900033-404";
                    public const string AccessTokenNotFound = "7x0900034-404";
                    public const string UserSubstitutionNotFound = "7x0900035-404";
                    public const string EVAlogMailFailed = "7x0900036-500";
                    public const string AccountDetailsNotFound = "7x0900037-404";
                    public const string AccessTokenNotProvidedInRequest = "7x0900038-400";
                    public const string AccessTokenIsNotValid = "7x0900039-400";
                    public const string ApplicationTypeNotFound = "7x0900040-404";
                    public const string FilterValueNotFound = "7x0900041-404";
                    public const string UserDoesNotMatchIp = "7x0900042-400";
                    public const string AppTypeDoesNotMatchIp = "7x0900043-400";
                    public const string PortalNotInWorkingHours = "7x0900044-403";
                    public const string RuleIdNotFound = "7x0900045-404";
                    public const string DealerNotFound = "7x0900046-404";
                    public const string TanExistingCustomerWrong = "7x0900047-406";
                    public const string TanExistingCustomerLifetime = "7x0900048-416";
                    public const string UserHasPenalty = "7x0900049-403";
                    public const string ElearningNotFound = "7x0900050-500";
                    public const string ActivationCodeHasConflicted = "7x0900051-409";
                    public const string ConfigRulesIsNotAllowedForVoid = "7x0900052-401";

                }
            }

            public static class Customer
            {
                public const string AuthTokenFailed = "4x0000001-401";
                public const string CustomerTokenNotProvided = "4x0000002-500";
                public const string AtuhTokenExpired = "4x0000003-401";
                public const string CustomerBooked = "4x0000004-500";
                public const string CustomerBookable = "4x0000005-500";
                public const string PasswordEmpty = "4x0000006-400";
                public const string CustomerNotFound = "4x0000007-404";
                public const string CustomerNotFoundCUS = "4x0000008-400";
            }

            public static class Booking
            {
                public const string InitiateFailed = "5x0000001";
                public const string DocumentFailed = "5x0000002";
                public const string DocumentOrder = "5x0000003";
                public const string ConfirmFailed = "5x0000004";
                public const string OptionMissingEpm = "5x0000004-400";
                public const string InvalidLigType = "5x0000005-400";
                public const string InvalidOrderType = "5x0000006-400";
                public const string OrderNotExist = "5x0000007-404";
                public const string ProcessNotExist = "5x0000008-404";
                public const string OrderKeyIndexError = "5x0000009-500";
                public const string ContractIdNotProvided = "5x0000010-400";
                public const string MsisdnNotProvided = "5x0000011-400";
                public const string ContractNotFound = "5x0000012-404";
                public const string OrderNotFound = "5x0000013-404";
                public const string CustomerNotFound = "5x0000014-404";
                public const string OrderIndexWrong = "5x0000015-400";
            }

            public static class Fraud
            {
                public const string Blocked = "11x0000001-403";
                public const string CanNotLogin = "11x0000002-403";
                public const string InvalidMask = "11x0000003-406";
                public const string InvalidFieldsGuess = "11x0000003-407";
                public const string ItemExists = "11x0000004-400";
                public const string MsisdnBlocked = "11x0000005-403";
                public const string MaskNotFound = "11x0000006-400";
                public const string BrandNotFound = "11x0000007-404";
                public const string CachedProcessNotFound = "11x0000008-404";
                public const string MaskServicepinFailed = "11x0000008-500";
            }

            public static class Storage
            {
                public const string SaveFailed = "6x0000001";
                public const string GetFailed = "6x0000001";
            }

            public static class Security
            {
                public const string IpRulesValidation = "7x0000001-403";
                public const string VoidAccessError = "7x0000002-403";
                public const string SelfAccessError = "7x0000003-403";
                public const string JwtIssue = "7x0000004-{0}";
                public const string SystokenCredentials = "7x0000005-500";
                public const string JwtSchemaMissconfiguration = "7x0000006-500";
            }

            public static class Database
            {
                public const string ConnectionFailed = "2x0000001";
                public const string InsertFailed = "2x0000002";
                public const string UpdateFailed = "2x0000003";
                public const string DeleteFailed = "2x0000004";
                public const string NotFound = "2x0000005";
                public const string DataMissmatch = "2x0000006";
                public const string AddFailed = "2x0000007";
            }

            public static class PdfSigner
            {
                public const string InitialCallToRegisterPdfForSigningFailed = "9x0000001-400";
                public const string DownloadCallPdfForSigningFailed = "9x0000002-400";
                public const string DownloadCallImageForSigningFailed = "9x0000003-400";
                public const string DownloadCallMissingPdf = "9x0000004-400";
                public const string InvalidPdf = "9x0000005-400";
            }

            public static class Shop
            {
                public const string KeyNotProvided = "8x0000001-400";
                public const string OrderNotFound = "8x0000002-404";
                public const string ProductNotFound = "8x0000003-404";
                public const string VoidNotProvided = "8x0000004-404";
            }

            public static class Mongo
            {
                public const string ServerUnavailable = "10x0000001-500";
                public const string CollectionNotFound = "10x0000002-404";
                public const string EntityNotFound = "10x0000003-404";
            }
        }

        public static class Mvc
        {
            public const string Model = "model";

            public const string Context = "context";
        }

        public static class ConfigKeys
        {
            public static readonly string Tools = "Tools";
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
            public const string WindowId = "windowId";
            public const string Token = "token";
        }

        public static class BrandKeys
        {
            public const string Vodafone = "vf";
            public const string VodafoneBusiness = "vfb";
            public const string Otelo = "otelo";
            public const string Cable = "kabel";
            public const string Cable2 = "cable";
            public const string Tivano = "tivano";
            public const string Dsl = "dsl";
            public const string Dsl2 = "dsl2";
            public const string Unity = "unity";
            public const string Multi = "multi";

            public static List<string> All => new List<string>()
            {
                Vodafone, Otelo, Cable, Dsl, Unity, Dsl2, Tivano
            };

            public static List<string> Pares => new List<string>()
            {
                Vodafone, VodafoneBusiness, Dsl, Tivano, Dsl2
            };
        }

        public static class MessageEndpoints
        {
            public const string Availability = "avl";
            public const string AvailabilityResponse = "avl-res";
        }

        public static class Brands
        {
            public const string UnityMediaKey = "UME";
        }

        public static class Hubs
        {
            public const string Portal = "portal";

            public const string DefCon = "defcon";
        }

        public static class AuthSchema
        {
            public const string SSO = "SSO";
        }

        public static class CatKeys
        {
            public const string Vodafone = "vf";
            public const string Otelo = "otelo";
            public const string Tv = "tv";
            public const string Internet = "fn";
        }

        public static class KibanaIndexPatterns
        {
            public const string Logstatsh = "logstash-*";
            public const string Logs = "logs-*";
            public const string Metrics = "metrics-*";
        }

        public static class Containers
        {
            public const string Storage = "storage";
            public const string Store = "store";
            public const string Booking = "booking";
            public const string Epm = "epm";
            public const string Am = "am";
            public const string Io = "io";
            public const string Osf = "osf";
            public const string TesterMvc = "testerMvc";
            public const string Cable = "cable";
            public const string Gateway = "gateway";
            public const string Log = "log";
            public const string Vodafone = "vf";
            public const string Epos = "epos";
            public const string Easy3Local = "easy3local";
            public const string Easy3 = Easy3Local; // Only the Easy3Local is present in the Containers.ENV.json.
            public const string Scim = "scim";
            public const string Support = "support";
            public const string Srg = "srg";
        }

        public static class Users
        {
            public const string UserSystem = "usys";
        }

        public static class InterfaceKeys
        {
            public const string ApiBrand = "apiBrand";
            public const string ApiBridge = "apiBridge";
            public const string ApiBridgeSms = "apiBridgeSms";
            public const string ApiBridgeMail = "apiBridgeMail";

            public const string RemoteJournal = "remoteJournal";
            public const string EVAEndpoint = "EVAEndpoint";
            public const string AMBase = "AMBase";
            public const string Easy3Provis = "Easy3Provis";
            public const string SsoOidc = "SsoOidc";
        }

        public static class HttpContentType
        {
            public const string ApplicationJson = "application/json";
            public const string ApplicationJsonUTF = "application/json; charset=utf-8";
            public const string ApplicationFormUrlEncoded = "application/x-www-form-urlencoded";
            public const string ApplicationPdf = "application/pdf";
            public const string ApplicationPdfUTF = "application/pdf; charset=UTF-8";
            public const string ApplicationXML = "application/xml";
            public const string ApplicationCsv = "application/csv";
            public const string ApplicationZip = "application/zip";
            public const string ImageJpeg = "image/jpeg";
            public const string Any = "*/*";
        }

        public static class HttpHeaders
        {
            public const string Authorization = "Authorization";
            public const string ReadHeaderCrashed = "InvalidHeader";
            public const string XTransaction = "X-Transaction-ID";
            public const string CorrelationId = "x-correlation-id";
            public const string ContentType = "Content-Type";
            public const string Accept = "Accept";
            public const string ContentLength = "Content-Length";
            public const string ContentTransferEncoding = "Content-Transfer-Encoding";
            public const string UserAgent = "User-Agent";
        }

        public static class ContentEncoding
        {
            public const string Plain = "plain";
            public const string Base64 = "base64";
        }

        public static class AuthTypes
        {
            public const string Bearer = "Bearer";
            public const string BearerSpace = "Bearer ";
            public const string Basic = "Basic";
        }

        public static class Otelo
        {
            public static class Markets
            {
                public const string Credit = "PUC";
                public const string Debit = "PUA";
            }
        }

        public static class Links
        {
            public const string Prod = "www.vf-easy.de";
        }

        public static class EmailSubjects
        {
            public const string Welcome = "Ihre VF-EASY Händlerportal Aktivierung";
        }

        public static class TemplateNames
        {
            public const string Welcome = "Welcome";
            public const string ResetPassword = "ResetPassword";
            public const string Raw = "Raw";
        }

        public static class Email
        {
            public static class Placeholders
            {
                public const string Style = "[[style]]";
                public const string Title = "[[title]]";
                public const string Template = "[[template]]";
            }

            public static class TemplateNames
            {
                public const string Styles = "styles.css";
            }

            public static class Properties
            {
                public const string Link = "link";
                public const string Title = "title";
            }

            public static class PropertyValues
            {
                public const string Link = "https://vf-easy.de";
            }
        }

        public static class Strings
        {
            public const string Mock = "mock";

            public const string True = "true";

            public const string False = "false";
        }

        public static class ApplicationTypes
        {
            public const string ContractManager = "ContractManager";

#pragma warning disable SA1401 // Fields should be private
            public static Dictionary<string, string> Keys = new Dictionary<string, string>
#pragma warning restore SA1401 // Fields should be private
            {
                { ContractManager, "cm" },
            };
        }

        public static class ValidationMessages
        {
            public const string MsisdnTooShort = "Die MSISDN ist zu kurz.";
            public const string InvalidPrefix = "Prefix ist ungültig.";
            public const string MsisdnNotNumeric = "Die MSISDN muss numerisch sein.";
            public const string InvalidMsisdn = "Die MSISDN  ist ungültig.";
            public const string CUSNotFound = "Der Kunde wurde nicht gefunden.";
        }

        public static class Separators
        {
            public const string DsDefaultSeparator = "<->";
        }

        public static class General
        {
            public const string NA = "k.A.";

            public const string EasyPortal = "EasyPortal";
        }
    }
}
