namespace Light.Easy.Web.EPM.Api
{
    using AutoMapper;

    public class Maps : Profile
    {
        public Maps()
        {

            this.ForAllMaps((obj, cfg) => cfg.ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)));
        }
    }
}
