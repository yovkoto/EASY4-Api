namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Web.Otelo.Domain.Model.Validation;
    using Light.Easy.Web.Otelo.Domain.Response;

    public class ValidateAddressResponse : OteloBaseResponse, IApiResponse<Domain.Model.Validation.Address>
    {
        //public void SetData(IEnumerable<Promotion> data) { this.bookablePromotions = data; }
        public new Address data { get; set; }
    }
}
