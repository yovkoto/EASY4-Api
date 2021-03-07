namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Models;

    public class OteloBaseResponse : ApiResponse<object>
    {
        public ApiError error { get; set; }

        public bool ok { get; set; }
    }
}
