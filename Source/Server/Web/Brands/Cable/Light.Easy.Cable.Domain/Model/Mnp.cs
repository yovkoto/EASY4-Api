using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;

namespace Light.Easy.Cable.Domain.Model
{
    public class Mnp
    {
        public HandDataInLater handDataInLater { get; set; }

        public PortingInformation portingInformation { get; set; }

        public CancelContractWithoutPorting cancelContractWithoutPorting { get; set; }

        public CancelCarrierContract cancelCarrierContract { get; set; }
    }

    public class CancelContractWithoutPorting : CancelContractBase
    {
    }

    public class CancelCarrierContract : CancelContractBase
    {
        public PortingNumbers portingNumbers { get; set; }
    }

    public class CancelContractBase
    {
        public EndOfTermMode endOfTermMode = new EndOfTermMode();

        public CarrierIdentification carrierIdentification { get; set; }
    }

    public class HandDataInLater
    {
        public string carrier { get; set; }

        public EndOfTermMode endOfTermMode { get; set; }
    }

    public class PortingInformation
    {
        public bool cancelCarrierContract { get; set; }

        public CarrierIdentification carrierIdentification { get; set; }

        public EndOfTermMode endOfTermMode { get; set; }

        public PortingNumbers portingNumbers { get; set; }

        public NameSalutation subscriber { get; set; }
    }

    public class PortingNumbers
    {
        //public PrivatePhoneNumber phoneNumbers { get; set; }
        public PhoneNumber phoneNumbers { get; set; }
    }


    public class EndOfTermMode
    {
        public string endDate { get; set; }
        public string endTerm { get; set; } = "NoTerm"; //"NoTerm" oder "AlreadyCanceled" oder "HandInLater"
    }

    public class CarrierIdentification
    {
        public CarrierIdentificationData other { get; set; }

        public CarrierIdentificationData vodafone { get; set; }
    }

    public class CarrierIdentificationData
    {
        public string carrier { get; set; }

        public string carrierCustomerId { get; set; }

        public PhoneNumber identificationPhoneNumber { get; set; }
    }

    public class ApiMnp : BaseModelContext<string>, IContainsError
    {
        public Mnp mnp { get; set; }
    }
}
