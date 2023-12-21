namespace Light.Easy.Ds.Domain.Dtos
{
    using Newtonsoft.Json;

    public class SignStartRequest : Messages.SignStartRequestMessage
    {
        public new string[] Files { get; set; }

        [JsonIgnore]
        public new string FileCollection { get; set; }
    }
}
