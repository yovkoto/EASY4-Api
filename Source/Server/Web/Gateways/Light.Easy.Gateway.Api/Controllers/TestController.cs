namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using System;
    using System.Threading.Tasks;

    public class TestController : EasyBaseController
    {
        [HttpGet]
        public async Task Get()
        {
            object obj = "Hello there";

            OperationContext context = new OperationContext
            {
                Id = Guid.NewGuid(),
                Principal = EasyPrincipal.FromContext(this.HttpContext),
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Hub,
                    Hub = new OperationHub()
                    {
                        MethodName = "SendMessage",
                        HubName = "PortalHub"
                    }
                }
            };

            await context.ReactAsync(null, obj);
        }
    }
}
