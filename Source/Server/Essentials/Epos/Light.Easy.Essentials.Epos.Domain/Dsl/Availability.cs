namespace Light.Easy.Essentials.Epos.Domain.Dsl
{
    using Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using static Light.Easy.Domain.Common.Constants;

    [Serializable()]
    [XmlRoot(ElementName = "requests")]
    //[ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_DSL_AVAILABILITY_REQ_2011_001.xsd\"")]
    public class AvailabilityRequest : DslEposModel
    {
        public AvailabilityRequest()
        {
            this.NoNamespaceSchemaLocation = Constants.XmlNamespaces.AvailabilityRequestType;
        }

        [XmlAttribute(AttributeName = "noNamespaceSchemaLocation",
            Namespace = Constants.XmlNamespaces.DefaultXmlSchema)]
        public string NoNamespaceSchemaLocation { get; set; }

        public Availability dslAvailability { get; set; }

        public override Type TargetType => typeof(AvailabilityResponse);

        public override IBaseInner GetInner() => this.dslAvailability;

        public override EposResult Parse(EposCacheItem item)
        {
            EposResult temp = base.Parse(item);

            var dslAvailability = ((AvailabilityResponse)temp.Data).dslAvailability;

            string areaCode = dslAvailability.availablePackages.areaCode;
            string asb = dslAvailability.availablePackages.asb;
            //todo: check if the length of the packages and allPackages is the same
            var packages = dslAvailability.packages;
            var allPackages = dslAvailability.availablePackages.allPackages;

            var products = packages.Select((package, index) =>
            {
                var bandwidthItems = package.bandwidthItems;

                var properties = bandwidthItems.SelectMany(bi => new Dictionary<string, object>
                {
                    { "connectionTypes", bi.connectionTypes.Select(ct => ct.connectionType) },
                    { "asb", asb },
                    { "areaCode", areaCode },
                    { "offeredAccessTechnology", bi.accessTechnology },
                    { "bandwidth", bi.bandwidth }
                }).ToDictionary(kv => kv.Key, kv => kv.Value);

                bool hasComfort = allPackages.ElementAt(index).bandwidthItems.FirstOrDefault()?.HasComfort ?? false;
                properties.Add("hasComfort", hasComfort);

                return new AvailabilityProduct { Id = package.packageId, Properties = properties };
            }).ToList();

            temp.Result = new AvailabilityBrand(BrandKeys.Dsl)
            {
                Id = BrandKeys.Dsl,
                Products = products,
                AdditionalConfig = dslAvailability.availabilityMessage,
                Status = ERequestStatus.Done
            };

            return temp;
        }

        [Serializable()]
        public class Availability : BaseInner
        {
            public AvailabilityAddress dslCustomerAddress { get; set; }
        }

        [Serializable]
        public class AvailabilityAddress
        {
            [XmlElement("postcode")] public string Zip { get; set; }

            [XmlElement("city")] public string City { get; set; }

            [XmlElement("street")] public string Street { get; set; }

            [XmlElement("housenumber")] public string Nr { get; set; }
        }
    }
}
