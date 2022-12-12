namespace Light.Easy.Tivano.Domain.Response
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Models;

    public class TivanoBaseResponse : ApiResponse<object>
    {
        public ApiError Error { get; set; }

        public bool Ok { get; set; }
    }
}
