namespace Light.Easy.Web.Cable.Domain.Response
{
    using Light.Easy.Domain.Common.Models;

    public class CableBaseResponse
    {
        public ApiError error { get; set; }

        public bool ok { get; set; }
    }
}
