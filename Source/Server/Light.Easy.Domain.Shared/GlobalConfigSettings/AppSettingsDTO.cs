namespace Light.Easy.Domain.Shared.GlobalConfigSettings
{
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Domain.Shared.GlobalConfigSettings.DsConfigSettings;
    using Light.Easy.Domain.Shared.GlobalConfigSettings.EposConfigSettings;
    using Light.Easy.Domain.Shared.GlobalConfigSettings.OsfConfigSettings;

    public class AppSettingsDTO
    {
        public BlobStorageSettings? BlobStorageSettings { get; set; }

        public StaticOteloGlobalSettings? StaticOteloGlobal { get; set; }

        public EmailSettings? EmailSettings { get; set; }

        public ElasticsearchSettings? Elasticsearch { get; set; }

        public SwaggerSettings? Swagger { get; set; }

        public SerilogSettings? Serilog { get; set; }

        public EasySettings? Easy { get; set; }

        public ConnectionStrings? ConnectionStrings { get; set; }

        public OsfSettings? OsfSettings { get; set; }

        public EposSettings? EposSettings { get; set; }

        public DsSettings? DsSettings { get; set; }

        public DsBackupsSettings? DsBackupsSettings { get; set; }

        public ValidatePdfCriteriaSettings? ValidatePdfCriteriaSettings { get; set; }
    }
}
