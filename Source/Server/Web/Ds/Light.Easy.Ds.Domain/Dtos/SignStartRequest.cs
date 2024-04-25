namespace Light.Easy.Ds.Domain.Dtos
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;

    public class SignStartRequest : Messages.SignStartRequestMessage
    {
        public IEnumerable<DocumentDTO> Files { get; set; }

        [JsonIgnore]
        public new string FileCollection { get; set; }
    }
}
