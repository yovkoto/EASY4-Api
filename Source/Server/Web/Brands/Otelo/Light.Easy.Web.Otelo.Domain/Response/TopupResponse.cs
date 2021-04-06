namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using System;

    public class TopupSingleResponse : OteloBaseResponse, IApiResponse<TopupSingleDTO>
    {
        public new TopupSingleDTO data { get; set; }
    }

    public class TopupAutoResponse : OteloBaseResponse, IApiResponse<TopupAutoDTO>
    {
        public new TopupAutoDTO data { get; set; }
    }
}
