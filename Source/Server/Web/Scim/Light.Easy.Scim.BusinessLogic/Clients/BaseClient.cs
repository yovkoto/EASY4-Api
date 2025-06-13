namespace Light.Easy.Scim.BusinessLogic.Clients
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Light.Easy.Brand.Abstractions;
    using static Light.Easy.Domain.Common.Constants;

    public class BaseClient
    {
        protected IApiRequest PrepareRequest(IApiRequest request)
        {
            AppendSecurity(request);

            return request;
        }

        protected void AppendSecurity(IApiRequest request)
        {
            request.Headers ??= new Dictionary<string, string>();

            var brandApi = Easy.Domain.Common.Context.ContainerContext.Current.Configuration
                .Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBrand).First();

            var byteArray = Encoding.ASCII.GetBytes($"{brandApi.Username}:{brandApi.Password}");
            string encodeString = Convert.ToBase64String(byteArray);
            request.Headers.Add(Security.Authorization, "Basic " + encodeString);
        }
    }
}
