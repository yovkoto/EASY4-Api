namespace Light.Easy.Domain.Shared.Controllers
{
    using AutoMapper;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.DependencyInjection;

    [ApiController]
    [Route("[controller]")]
    public class EasyBaseController : ControllerBase
    {
        private IMapper mapper;

        protected IMapper Mapper => this.mapper ??= this.HttpContext.RequestServices.GetService<IMapper>();

        public const string PathSeparator = "/";
        public const string Id = "{id}";
    }
}