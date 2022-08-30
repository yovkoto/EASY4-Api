namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;

    public class PromotionsResponse : OteloBaseResponse, IApiResponse<List>
    {
        public new List Data { get; set; }
    }
}
