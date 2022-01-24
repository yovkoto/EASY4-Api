namespace Light.Easy.Core.Storage.Azure.Domain
{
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
            public const string ContractSummaryXMLs = "contract-summary-xmls";
        }
    }
}
