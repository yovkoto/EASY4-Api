namespace Light.Easy.T4.Backbone.MicroserviceConfiguration
{
    public class MicroserviceConfigurationInfo
    {
        public string Project { get; set; }
        public string ContainerName { get; set; }
        public int Port { get; set; }
        public Environments[] Environments { get; set; }
    }
}
