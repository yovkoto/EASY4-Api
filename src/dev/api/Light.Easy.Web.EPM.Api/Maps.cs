using AutoMapper;
using Light.Easy.Models.DTO.Store;
using Light.Easy.Store.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Light.Easy.Web.EPM.Api
{
    public class Maps : Profile
    {
        public Maps()
        {
            this.CreateMap<Option, OptionDTO>()
                .ForMember(x => x.excludes, y => y.MapFrom(z => z.excludesOptions.Select(x=>x.exclude.key)));

            this.ForAllMaps((obj, cfg) => cfg.ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)));
        }
    }
}
