namespace Light.Easy.Fibre.BusinessLogic.FibreConfigSettings
{
    public class AppSettingsDTO
    {
        public SwaggerSettings Swagger { get; set; }
        public SerilogSettings Serilog { get; set; }
        public ConnectionStrings ConnectionStrings { get; set; }
        public EasySettings Easy { get; set; }
    }
}
