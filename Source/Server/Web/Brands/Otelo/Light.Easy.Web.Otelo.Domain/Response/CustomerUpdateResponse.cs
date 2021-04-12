using Light.Easy.Brand.Abstractions;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class CustomerUpdateResponse : OteloBaseResponse, IApiResponse<Model.Customer.Customer>
    { 
        public new Model.Customer.Customer data { get; set; }
    }
}
