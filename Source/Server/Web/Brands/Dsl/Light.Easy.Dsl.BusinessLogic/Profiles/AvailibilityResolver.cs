namespace Light.Easy.Dsl.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Domain.Messaging.Responses;
    using System.Collections.Generic;
    using System.Xml.Linq;

    public class AvailibilityResolver : IValueResolver<XElement, AvailabilityBrand, List<AvailabilityProduct>>
    {
        public List<AvailabilityProduct> Resolve(XElement source, AvailabilityBrand destination, List<AvailabilityProduct> destMember, ResolutionContext context)
        {
            var prods = new List<AvailabilityProduct>(); // TODO MAP TO XML

            return prods;
        }
    }
}
