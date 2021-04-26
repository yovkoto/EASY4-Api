namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class MnpProviderDTO : BaseModelContext<string>, IContainsError
    {
        public List<MnpNetwork> Networks { get; set; }
    }

    public class MnpProvider : BaseModel<string>
    {
        [JsonProperty]
        public string NetworkKey { get; set; }
    }

    public class MnpNetwork : BaseModel<string>
    { 
        public List<MnpProvider> Providers { get; set; }
    }
}
