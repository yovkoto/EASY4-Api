namespace Light.Easy.Web.Otelo.BusinessLogic.ConfigSettings
{
    public class OteloSettingsDTO
    {
        public StaticOteloGlobalSettings StaticOteloGlobal { get; set; }

        public SwaggerSettings Swagger { get; set; }

        public SerilogSettings Serilog { get; set; }

        public EasySettings Easy { get; set; }
    }
}
