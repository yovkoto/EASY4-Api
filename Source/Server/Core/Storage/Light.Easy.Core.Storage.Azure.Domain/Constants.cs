namespace Light.Easy.Core.Storage.Azure.Domain
{
    using MassTransit;

    public static class Constants
    {
        public static class BlobContainerNames
        {
            public const string EposInput = "epos-input";
            public const string EposOutput = "epos-output";
            public const string EposDones = "epos-dones";
            public const string EposError = "epos-error";

            public const string CallbackDocuments = "callback-documents";
            public const string Contracts = "contracts";
            public const string Signed = "signed";
            public const string ContractSummaryXMLs = "contract-summary-xmls";

            public const string CsvTemoUctDialer = "csv-temo-uctdialer";
            public const string CsvEmailBlackList = "csv-email-blacklist";

            public const string StaticFiles = "static";
            public const string IoNba = "io-nba";
            public const string Elearning = "elearning";

            public const string IdNow = "idnow";

            public const string VfSftp = "vodafone-sftp";
            public const string Archive = "archive";
            public const string OneDMS = "OneDMS";
            public const string ArchiveContracts = "contracts";
            public const string ArchiveDocuments = "documents";

            public const string OteloGlobal = "otelo-global";

            public const string TempAvl = "temp-avl";
        }

        public static class BlobTags
        {
            public const string Name = "name";
            public const string Date = "date";
            public const string Parent = "parent";
            public const string Id = "id";
        }
    }
}
