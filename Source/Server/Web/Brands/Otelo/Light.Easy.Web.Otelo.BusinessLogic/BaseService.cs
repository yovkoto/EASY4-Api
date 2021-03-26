namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Web.Otelo.Domain.Model;

    public class BaseService
    {
        protected IApiRequest PrepareRequest(IApiRequest request, AuthToken authorization = null)
        {
            if (request.authRequired)
            {
                this.AppendSecurity(request, authorization);
            }

            return request;
        }

        protected void AppendSecurity(IApiRequest request, AuthToken authorization)
        {
            if (request.headers == null)
                request.headers = new System.Collections.Generic.Dictionary<string, string>();

            request.headers.Add(Constants.Security.Authorization, "Bearer " + authorization.token.accessToken);
        }
    }
}
