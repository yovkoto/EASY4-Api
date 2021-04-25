namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Models;

    public class CableBaseResponse : ApiResponse<object>
    {
        public ApiError Error { get; set; }

        public bool Ok { get; set; }
    }
}
