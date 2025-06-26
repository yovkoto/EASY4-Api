namespace Light.Easy.T4.Backbone.MicroServiceConfiguration
{
    public class MicroServiceConfigurationInfo
    {
        public string Project { get; set; }
        public string ContainerName { get; set; }
        public int Port { get; set; }
        public Environments[] Environments { get; set; }
    }
}
