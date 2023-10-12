namespace Light.Easy.Domain.Web.Filters
{
    using Light.Easy.Domain.Common;
    using Microsoft.AspNetCore.Mvc.Filters;

    public class OperationContextFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments != null)
            {
                if (context.ActionArguments.ContainsKey(Constants.Mvc.Context))
                {
                    var o = context.ActionArguments[Constants.Mvc.Context];

                    if (o != null)
                    {
                        if (o is Security.IOperationContext)
                        {
                            (o as Security.IOperationContext).HttpContext = context.HttpContext;
                        }
                    }
                }
            }
        }
    }
}
