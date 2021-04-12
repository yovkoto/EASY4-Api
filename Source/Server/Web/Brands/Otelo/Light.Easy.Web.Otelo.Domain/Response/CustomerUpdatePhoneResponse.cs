namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;

    public class CustomerUpdatePhoneResponse : OteloBaseResponse, IApiResponse<PhoneDTO>
    {
        public new PhoneDTO data { get; set; }
    }
}
