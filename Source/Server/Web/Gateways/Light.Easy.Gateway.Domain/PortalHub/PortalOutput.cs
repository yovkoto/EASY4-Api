namespace Light.Easy.Gateway.Domain.PortalHub
{
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors;

    public class PortalOutput
    {
        public ProcessDTO ProcessDTO { get; set; }

        public AntwortenForSubError AntwortenForSubError { get; set; }
    }
}
