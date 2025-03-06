namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses
{
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics;

    public class AvailabilityResponse : AvailabilityResponseRaw
    {
        public Specifics Specifics { get; set; }

        public AvailabilityResponse()
        {
            Specifics = new Specifics();
        }
    }
}
