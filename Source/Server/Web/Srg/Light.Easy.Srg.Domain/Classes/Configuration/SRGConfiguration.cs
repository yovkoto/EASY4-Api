namespace Light.Easy.Srg.Domain.Classes.Configuration
{
    public class SRGConfiguration
    {
        public BackendSettings Backend { get; set; } = new BackendSettings();
        public UISettings UI { get; set; } = new UISettings();
    }
}
