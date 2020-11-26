using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Core.Web.Mvc
{
    public class EasyBaseController : ControllerBase
    {
        private IMapper mapper;

        protected IMapper Mapper => this.mapper ??= this.HttpContext.RequestServices.GetService<IMapper>();
    }
}
