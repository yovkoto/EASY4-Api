namespace Light.Easy.Scim.Domain.Classes.DTO.External.Responses
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Models;

    public class TivanoBrandServiceClientBaseResponse : ApiResponse<object>
    {
        public override ApiError Error { get; set; }

        public override bool Ok { get; set; }
    }
}
