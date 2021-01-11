namespace Light.Easy.Web.EPM.Api
{
    using AutoMapper;
    using Light.Easy.Models.DTO.Store;
    using Light.Easy.Store.Domain;
    using System.Linq;

    public class Maps : Profile
    {
        public Maps()
        {

            this.ForAllMaps((obj, cfg) => cfg.ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)));
        }
    }
}
