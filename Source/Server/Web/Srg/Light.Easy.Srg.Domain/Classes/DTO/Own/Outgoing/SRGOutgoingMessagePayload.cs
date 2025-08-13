namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing
{
    using System.Dynamic;

    public class SRGOutgoingMessagePayload
    {
        public ExpandoObject RawData { get; set; }
        public OutgoingMessageLegacyProperties Legacy {  get; set; }
    }
}
