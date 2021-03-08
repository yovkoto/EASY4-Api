using Light.Easy.Domain.Common;
using Light.Easy.Domain.Security;
using Light.Easy.Domain.Shared.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class ValidateAddressRequest : OteloBaseRequest
    {
        public ValidateAddressRequest(OperationContext context) : base(context)
        {
            this.url = $"/address/validate?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Post;
            var m = context.model as Model.Validation.Address;

            // we assume if the firstname is empty it is a pure validate address
            // needed for availability.check
            if (string.IsNullOrEmpty(m.firstname))
            {
                m.firstname = ContainerContext.Current.Configuration.GetProperty(Constants.ConfigurationProperties.DefaultFirstname);
                m.surname = ContainerContext.Current.Configuration.GetProperty(Constants.ConfigurationProperties.DefaultSurname);
                m.tariffIdentifier = int.Parse(ContainerContext.Current.Configuration.GetProperty(Constants.ConfigurationProperties.DefaultTariff));
            }

            this.model = m;
        }
    }
}
