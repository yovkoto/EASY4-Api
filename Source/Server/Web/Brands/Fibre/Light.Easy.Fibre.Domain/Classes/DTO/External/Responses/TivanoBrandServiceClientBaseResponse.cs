namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Responses
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Models;

    public class TivanoBrandServiceClientBaseResponse : ApiResponse<object>
    {
        public ApiError Error { get; set; }

        public bool Ok { get; set; }
    }
}
