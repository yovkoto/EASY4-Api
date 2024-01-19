namespace Light.Easy.Ds.Domain.Dtos
{
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class SignStartRequest : Messages.SignStartRequestMessage
    {
        public IEnumerable<DocumentDTO> Files { get; set; }

        [JsonIgnore]
        public new string FileCollection { get; set; }
    }
}
