namespace Light.Easy.Store.Domain.DeserializeModels
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    public class orderId
    {
        public double responseId { get; set; }

        public double text { get; set; }
    }

    public class dslAvailabilityCheckResult
    {
        public object available { get; set; }
    }

    public class existingCustomerCheckResult
    {
        public object insufficientData { get; set; }
    }

    public class radioAvailabilityCheckResult
    {
        public object available { get; set; }
    }

    public class responseStatus
    {
        public dslAvailabilityCheckResult dslAvailabilityCheckResult { get; set; }

        public existingCustomerCheckResult existingCustomerCheckResult { get; set; }

        public radioAvailabilityCheckResult radioAvailabilityCheckResult { get; set; }
    }

    public class dslCustomerAddress
    {
        public int postcode { get; set; }

        public string city { get; set; }

        public string street { get; set; }

        public int housenumber { get; set; }
    }

    public class talOrNonTal
    {
        public object nonTal { get; set; }

        public object tal { get; set; }
    }

    public class tvCenterOptions
    {
        public string tvCenterOptionKey { get; set; }

        public bool tvCenterOptionValue { get; set; }
    }

    public class tvCenter
    {
        public string tvCenterProduct { get; set; }

        public List<tvCenterOptions> tvCenterOptions { get; set; }
    }

    [XmlRoot(ElementName = "connectionType")]
    public class ConnectionType
    {
        public string connectionType { get; set; }

        public tvCenter tvCenter { get; set; }
    }

    public class connectionTypes
    {
        public List<ConnectionType> connectionType { get; set; }
    }

    public class bandwidthItem
    {
        public string technology { get; set; }

        public string accessTechnology { get; set; }

        public bool isNGN { get; set; }

        public string bandwidth { get; set; }

        public talOrNonTal talOrNonTal { get; set; }

        public connectionTypes connectionTypes { get; set; }

        public bool vectoringIndicator { get; set; }

        public bool unicastIndicator { get; set; }

        public bool layer2Indicator { get; set; }

        public bool presalesIndicator { get; set; }

        public indoorOutdoor indoorOutdoor { get; set; }
    }

    public class bandwidthList
    {
        public bandwidthItem bandwidthItem { get; set; }
    }

    public class package
    {
        public string packageId { get; set; }

        public bandwidthList bandwidthList { get; set; }

        public object increasedUpstreamPossible { get; set; }
    }

    public class availabilityMessages
    {
        public string item { get; set; }

        public string message { get; set; }
    }

    public class indoorOutdoor
    {
        public object indoor { get; set; }
    }

    public class umtsRadio
    {
        public List<bandwidthItem> bandwidthItem { get; set; }
    }

    public class lteRadio
    {
        public List<bandwidthItem> bandwidthItem { get; set; }
    }

    public class radioAvailability
    {
        public umtsRadio umtsRadio { get; set; }

        public lteRadio lteRadio { get; set; }
    }

    public class keyValue
    {
        public string key { get; set; }

        public string value { get; set; }
    }

    public class additionalInformation
    {
        public keyValue keyValue { get; set; }
    }

    public class hvtInformation
    {
        public string cableType { get; set; }

        public string hvtTnb { get; set; }

        public string hvtRegion { get; set; }

        public int hvtPostcode { get; set; }

        public string hvtCity { get; set; }

        public string hvtStreet { get; set; }

        public additionalInformation additionalInformation { get; set; }
    }

    public class availablePackages
    {
        public List<package> package { get; set; }

        public List<availabilityMessages> availabilityMessages { get; set; }

        public radioAvailability radioAvailability { get; set; }

        public int areaCode { get; set; }

        public int asb { get; set; }

        public hvtInformation hvtInformation { get; set; }

        public int maxLTEBandwidthAvailable { get; set; }
    }

    public class dslAvailability
    {
        public orderId orderId { get; set; }

        public responseStatus responseStatus { get; set; }

        public int voId { get; set; }

        public dslCustomerAddress dslCustomerAddress { get; set; }

        public object customerHasArcorLine { get; set; }

        public availablePackages availablePackages { get; set; }
    }

    [XmlRoot(ElementName = "responses")]
    public class Responses
    {
        public dslAvailability dslAvailability { get; set; }
    }
}