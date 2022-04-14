namespace Light.Easy.Epos.Web.Controllers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class EposController : ControllerBase
    {
        private readonly IBus bus;

        private readonly ILogger<EposController> logger;
        private readonly ICache cache;

        public EposController(IBus bus, ILogger<EposController> logger, ICache cache)
        {
            this.bus = bus;
            this.logger = logger;
            this.cache = cache;
        }

        [HttpPost]
        public async Task MakeRequest(IFormFile file)
        {
            if (file == null || file.Length == 0 || string.IsNullOrEmpty(file.FileName) || !file.FileName.EndsWith(".xml"))
            {
                throw new System.ArgumentException("Invalid file (Missing filename or file size is 0 or is not .xml extension");
            }

            string requestor = Request.Headers["X-Forwarded-For"].ToString();

            logger.LogInformation($"Recieved input file from: {requestor}");

            string orderId = file.FileName.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries)[0];
            string key = $"{ContainerContext.Current.Configuration.AppKey}:requests:{orderId}";
            var cacheObj = await this.cache.GetObjectAsync<string>(key);
            if (cacheObj != null) // route to the same pod used last time
            {
                var sendEndpoint = await bus.GetSendEndpoint(new Uri($"queue:{cacheObj}"));
                await sendEndpoint.Send<IEposRequestMessage>(new
                {
                    file.FileName,
                    Requestor = requestor,
                    Xml = file.OpenReadStream(),
                    InputCreated = DateTime.Now
                });
            }
            else
            {
                await this.bus.Publish<IInitialEposRequestMessage>(new
                {
                    file.FileName,
                    Requestor = requestor,
                    Xml = file.OpenReadStream(),
                    InputCreated = DateTime.Now
                });
            }
        }

        //[HttpPost("[action]")]
        //public async Task MakeRequestMulti(IEnumerable<IFormFile> files)
        //{
        //    string requestor = Request.Headers["X-Forwarded-For"].ToString();

        //    foreach (var file in files)
        //    {
        //        if (file == null || file.Length == 0 || string.IsNullOrEmpty(file.FileName) || !file.FileName.EndsWith(".xml"))
        //        {
        //            throw new System.ArgumentException("Invalid file (Missing filename or file size is 0 or is not .xml extension");
        //        }

        //        await this.bus.Publish<IEposRequestMessage>(new
        //        {
        //            file.FileName,
        //            Requestor = requestor,
        //            Xml = file.OpenReadStream(),
        //            InputCreated = DateTime.Now
        //        });
        //    }
        //}
    }
}
