using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Data.DTO
{
    public class MnpProviderDTO : BaseModelContext<string>, IContainsError
    {
        public List<MnpNetwork> networks { get; set; }
    }

    public class MnpProvider : BaseModel<string>
    {
        [JsonProperty]
        public string networkKey { get; set; }
    }

    public class MnpNetwork : BaseModel<string>
    { 
        public List<MnpProvider> providers { get; set; }
    }
}
