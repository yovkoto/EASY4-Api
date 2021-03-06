namespace Light.Easy.Web.Cable.Domain.Response
{
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Common.Models;

    public class CableBaseResponse : ApiResponse<object>
    {
        public ApiError error { get; set; }

        public bool ok { get; set; }
    }
}
