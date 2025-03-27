namespace Light.Easy.Web.Support.BusinessLogic.Services
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;

    public class TmBaseService
    {
        protected IApiRequest PrepareRequest(IApiRequest request, string authorization = null, bool isBasicToken = false)
        {
            if (request.AuthRequired)
            {
                if (authorization == null)
                {
                    throw new EasyException(ErrorCodes.Customer.CustomerTokenNotProvided);
                }

                AppendSecurity(request, authorization, isBasicToken);
            }

            return request;
        }

        private static void AppendSecurity(IApiRequest request, string authorization, bool isBasicToken)
        {
            request.Headers ??= new System.Collections.Generic.Dictionary<string, string>();
            if (isBasicToken)
            {
                request.Headers.Add(Security.Authorization, "Basic " + authorization);
            }
            else
            {
                request.Headers.Add(Security.Authorization, "Bearer " + authorization);
            }
        }
    }
}
