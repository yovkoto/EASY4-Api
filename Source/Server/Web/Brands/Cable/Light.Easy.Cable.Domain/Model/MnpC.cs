namespace Light.Easy.Cable.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class MnpC
    {
        public List<Carrier> carriers { get; set; }
        public List<CarriersDsl> carriersDsl { get; set; }
    }
    public class Carrier
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class CarriersDsl
    {
        public string id { get; set; }
        public string name { get; set; }
        public bool requiresBuildingDetails { get; set; }
    }

    public class ApiMnpC : BaseModelContext<string>, IContainsError
    {
        public MnpC mnp { get; set; }
    }
}
