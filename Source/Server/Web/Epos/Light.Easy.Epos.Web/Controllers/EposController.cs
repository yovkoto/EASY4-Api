namespace Light.Easy.Epos.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Epos.Domain.Model;
    using MassTransit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("[controller]")]
    public class EposController : ControllerBase
    {
        //private readonly IBus bus;
        //private readonly ICache cache;
        //private readonly ILogger<EposController> logger;
        //private readonly IEposLoadService loadService;

        //public EposController(IBus bus, ILogger<EposController> logger, ICache cache, IEposLoadService loadService)
        //{
        //    this.bus = bus;
        //    this.logger = logger;
        //    this.cache = cache;
        //    this.loadService = loadService;
        //}

        //[HttpPost]
        //public async Task MakeRequest(IFormFile file)
        //{
        //    if (file == null || file.Length == 0 || string.IsNullOrEmpty(file.FileName) || !file.FileName.EndsWith(".xml"))
        //    {
        //        throw new ArgumentException("Invalid file (Missing filename or file size is 0 or is not .xml extension");
        //    }

        //    string requestor = this.Request.Headers["X-Forwarded-For"].ToString();
        //    this.logger.LogInformation($"Received input file from: {requestor}");

        //    string orderId = file.FileName.Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries)[0];
        //    var eposClient = await this.loadService.CheckEachEposClient(orderId);

        //    string key = $"{eposClient.Key}:requests:{orderId}";
        //    string endpointName = await cache.GetObjectAsync<string>(key);

        //    //v.g. this case locally always breaks unless we flush all in redis
        //    if (endpointName != null) // route to the same pod used last time
        //    {
        //        await this.loadService.SetEposLoadData(eposClient.Key, DateTime.Now, default, 1);
        //        ISendEndpoint sendEndpoint = await this.bus.GetSendEndpoint(new Uri($"queue:{endpointName}"));
        //        await sendEndpoint.Send<IEposRequestMessage>(new
        //        {
        //            file.FileName,
        //            Requestor = requestor,
        //            Xml = file.OpenReadStream(),
        //            InputCreated = DateTime.Now,
        //        });
        //    }
        //    else
        //    {
        //        await this.bus.Publish<IInitialEposRequestMessage>(new
        //        {
        //            file.FileName,
        //            Requestor = requestor,
        //            Xml = file.OpenReadStream(),
        //            InputCreated = DateTime.Now,
        //        });
        //    }
        //}

        //[HttpGet]
        //[Route("clients-down")]
        //public async Task<ICollection<KeyValuePair<string, EposClientData>>> GetEposClientsDown()
        //{
        //    return await this.loadService.GetAllEposClientsDown();
        //}

        // [HttpPost("[action]")]
        // public async Task MakeRequestMulti(IEnumerable<IFormFile> files)
        // {
        //    string requestor = Request.Headers["X-Forwarded-For"].ToString();

        // foreach (var file in files)
        //    {
        //        if (file == null || file.Length == 0 || string.IsNullOrEmpty(file.FileName) || !file.FileName.EndsWith(".xml"))
        //        {
        //            throw new System.ArgumentException("Invalid file (Missing filename or file size is 0 or is not .xml extension");
        //        }

        // await this.bus.Publish<IEposRequestMessage>(new
        //        {
        //            file.FileName,
        //            Requestor = requestor,
        //            Xml = file.OpenReadStream(),
        //            InputCreated = DateTime.Now
        //        });
        //    }
        // }
    }
}
