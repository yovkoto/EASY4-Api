namespace Light.Easy.Domain.Shared.Context
{
    using Light.Easy.Domain.Shared.Configuration;

    public class ContainerContext
    {
        public static string ApiBrand { get { return "apiBrand"; } }

        public EasyConfiguration Configuration { get; private set; }

        public static ContainerContext Current { get; set; }

        public ContainerContext(EasyConfiguration config)
        {
            this.Configuration = config;
        }
    }
}
