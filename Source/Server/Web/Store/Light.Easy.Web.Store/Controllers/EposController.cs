namespace Light.Easy.Web.Store.Controllers
{
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Store.Domain.DeserializeModels;
    using Microsoft.AspNetCore.Mvc;

    public class EposController : EasyBaseController
    {
        public EposController()
        {
        }

        // /epos/reply/json and /epos/reply
        [HttpPost(nameof(Reply) + "/{**format}")]
        [FormatFilter]
        public ActionResult Reply(Antworten model)
        {
            return this.Ok(model);
        }

        // /epos/responses/json and /epos/responses
        [HttpPost(nameof(Responses) + "/{**format}")]
        [FormatFilter]
        public ActionResult Responses(Responses model)
        {
            return this.Ok(model);
        }

        // /epos/errors/json and /epos/errors
        [HttpPost(nameof(Errors) + "/{**format}")]
        [FormatFilter]
        public ActionResult Errors(Assignments model)
        {
            return this.Ok(model);
        }
    }
}