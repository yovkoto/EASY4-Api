namespace Light.Easy.Srg.Domain.Classes.DTO.External.Requests
{
    using Light.Easy.Domain.Common.Enums;

    public class SRGDispatcherRequest
    {
        public ERequestType Type { get; set; }
        public string ConnectionId { get; set; }
        public string WindowId { get; set; }
        public object Data { get; set; }
        public string Url { get; set; }
    }
}
