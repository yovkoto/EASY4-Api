namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using System;

    public class TopupResponse : OteloBaseResponse, IApiResponse<ToupAuto>
    {
        ToupAuto IApiResponse<ToupAuto>.data { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
