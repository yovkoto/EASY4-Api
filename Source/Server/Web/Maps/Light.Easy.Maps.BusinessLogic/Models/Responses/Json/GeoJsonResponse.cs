namespace Light.Easy.Maps.BusinessLogic.Models.Responses.Json
{
    public class GeoJsonResponse : BaseGoogleJsonResponse
    {
        public ResultModel[] Results { get; set; }
    }
}
