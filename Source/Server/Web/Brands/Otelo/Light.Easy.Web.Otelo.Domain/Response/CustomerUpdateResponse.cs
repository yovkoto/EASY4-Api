namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;

    public class CustomerUpdateResponse : OteloBaseResponse, IApiResponse<Model.Customer.Customer>
    { 
        public new Model.Customer.Customer Data { get; set; }
    }
}
