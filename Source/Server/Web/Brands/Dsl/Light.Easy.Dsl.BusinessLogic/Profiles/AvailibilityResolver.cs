namespace Light.Easy.Dsl.BusinessLogic.Profiles
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using AutoMapper;
    using Light.Easy.Domain.Messaging.Responses;

    public class AvailibilityResolver : IValueResolver<XDocument, AvailabilityBrand, List<AvailabilityProduct>>
    {
        public List<AvailabilityProduct> Resolve(XDocument source, AvailabilityBrand destination, List<AvailabilityProduct> destMember, ResolutionContext context)
        {
            var prods = new List<AvailabilityProduct>();

            string path = "/responses/dslAvailability/availablePackages/package";
            var nodeList = source.XPathSelectElements(path);

            foreach (XElement node in nodeList)
            {
                string packageId = node.Element("packageId").Value;

                var prod = new AvailabilityProduct()
                {
                    Id = packageId,
                    Name = packageId,
                    DslAvailabilityModel = new DslAvailabilityModel()
                    {
                        ConnectionTypes = node.XPathSelectElements("//connectionType/connectionType").Select(x => x.Value).ToArray()
                    }
                };

                prods.Add(prod);
            }

            return prods;
        }
    }
}
