namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;

    public class TopupSingleResponse : OteloBaseResponse, IApiResponse<TopupSingleDTO>
    {
        public new TopupSingleDTO Data { get; set; }
    }

    public class TopupAutoResponse : OteloBaseResponse, IApiResponse<TopupAutoDTO>
    {
        public new TopupAutoDTO Data { get; set; }
    }

    public class TopupSingleCreateResponse : OteloBaseResponse, IApiResponse<EmptyDTO>
    {
        public new EmptyDTO Data { get; set; }
    }

    public class TopupAutoUpdateResponse : OteloBaseResponse, IApiResponse<EmptyDTO>
    {
        public new EmptyDTO Data { get; set; }
    }

    public class TopupAutoDeleteResponse : OteloBaseResponse, IApiResponse<EmptyDTO>
    {
        public new EmptyDTO Data { get; set; }
    }
}
