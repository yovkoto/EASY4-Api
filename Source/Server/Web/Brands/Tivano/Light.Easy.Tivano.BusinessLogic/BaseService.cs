namespace Light.Easy.Tivano.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using static Light.Easy.Domain.Common.Constants;

    public class BaseService
    {

        protected IApiRequest PrepareRequest(IApiRequest request)
        {
            this.AppendSecurity(request);

            return request;
        }

        protected void AppendSecurity(IApiRequest request)
        {
            if (request.Headers == null)
            {
                request.Headers = new System.Collections.Generic.Dictionary<string, string>();
            }
                
            var brandApi = Easy.Domain.Common.Context.ContainerContext.Current.Configuration
                .Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBrand).First();

            var byteArray = Encoding.ASCII.GetBytes($"{brandApi.Username}:{brandApi.Password}");
            string encodeString = Convert.ToBase64String(byteArray);
            request.Headers.Add(Constants.Security.Authorization, "Basic " + encodeString);
        }
    }
}
