using Light.Easy.Brand.Abstractions;
using Light.Easy.Brand.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class CustomerResponse : OteloBaseResponse, IApiResponse<Customer>
    {
        public Customer data { get; set; }

        //public void SetData(Customer data) { this.customer = data; }
    }
}
