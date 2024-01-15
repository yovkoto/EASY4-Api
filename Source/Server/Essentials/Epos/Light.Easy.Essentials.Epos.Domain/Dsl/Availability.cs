namespace Light.Easy.Essentials.Epos.Domain.Dsl
{
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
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

        [XmlAttribute(AttributeName = "noNamespaceSchemaLocation", Namespace = Constants.XmlNamespaces.DefaultXmlSchema)]
        public string NoNamespaceSchemaLocation { get; set; }

        public Availability dslAvailability { get; set; }

        public override Type TargetType => typeof(AvailabilityResponse);

        public override IBaseInner GetInner() => this.dslAvailability;

        public override EposResult Parse(EposCacheItem item)
        {
            var temp = base.Parse(item);

            temp.Result = new AvailabilityBrand(BrandKeys.Dsl)
            {
                Products = ((AvailabilityResponse)temp.Data).dslAvailability.packages
                    .Select(x => new AvailabilityProduct()
                    {
                        Id = x.packageId
                    }).ToList()
            };

            return temp;
        }
    }

    [Serializable()]
    public class Availability : BaseInner
    {
        public AvailabilityAddress dslCustomerAddress { get; set; }
    }

    [Serializable]
    public class AvailabilityAddress
    {
        [XmlElement("postcode")]
        public string Zip { get; set; }

        [XmlElement("city")]
        public string City { get; set; }

        [XmlElement("street")]
        public string Street { get; set; }

        [XmlElement("housenumber")]
        public string Nr { get; set; }
    }
}
