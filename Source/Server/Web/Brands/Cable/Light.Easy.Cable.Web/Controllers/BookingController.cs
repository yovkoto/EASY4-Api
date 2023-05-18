namespace Light.Easy.Cable.Web.Controllers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using System.Collections.Generic;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Cable.BusinessLogic;
    using Microsoft.AspNetCore.Authorization;
    using Light.Easy.Domain.Common;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class BookingController : Controller
    {
        private readonly ICableService brandService;
        private readonly ILogger logger;
        private readonly IBus bus;

        public BookingController(ICableService brandService, ILogger<BookingController> logger, IBus bus)
        {
            this.brandService = brandService;
            this.logger = logger;
            this.bus = bus;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate([FromBody] OperationContextTyped<ProcessDTO> context)
        {
            return await EasyWrapper<OrderDTO>.RunAutoAsync<OrderDTO, OperationContextTyped<ProcessDTO>>(async () =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                this.logger.LogInformation($"booking by: {context.Principal.Identity.Name}");

                return await ((CableBrandService)this.brandService).InitiateAsync(context.Unwrap());
            },
            context,
            null);

            //context.Data = new OperationData() { Authorization = Request.Headers["Authorization"] };

            //var client = this.bus.CreateRequestClient<IOrderStartRequestMessage>();

            //using var request = client.Create(new
            //{
            //    CorrelationId = context.Id,
            //    OperationContext = context
            //});

            //var response = await request.GetResponse<IOrderStartResponseMessage>();

            //if (response == null)
            //{
            //    return BadRequest(); // Here is one return type
            //}

            //if (response.Message?.Error != null)
            //{
            //    var errorArr = response.Message.Error.Split(";");

            //    if (errorArr.Length > 1)
            //    {
            //        return StatusCode(int.Parse(errorArr[1]), errorArr[0]);
            //    }

            //    return StatusCode(500, errorArr[0]);// problem with database errorArr[0]
            //}

            //var Pdfs = new List<byte[]>();

            //var PdfFileNames = new List<string>();

            //for (int i = 0; i < response.Message.Items.Length; i++)
            //{
            //    Pdfs.Add(await response.Message.Items[i].Pdf.Value);
            //    PdfFileNames.Add(response.Message.Items[i].FileName);
            //}

            //return Ok(new
            //{
            //    Pdfs,
            //    PdfFileNames
            //});
        }

        [HttpPost("[action]")]
        public async Task<ActionResult> Confirm([FromBody] OperationContextTyped<ProcessDTO> model)
        {
            model.Data = new OperationData() { Authorization = Request.Headers["Authorization"] };
            var client = this.bus.CreateRequestClient<IOrdersRequestMessage>();
            using var request = client.Create(new
            {
                CorrelationId = model.Id,
                OperationContext = model
            });

            var response = await request.GetResponse<IOrdersResponseMessage>();
            if (response == null)
            {
                return BadRequest(); // Here is one return type
            }
            if (response.Message.Error != null)
            {
                var errorArr = response.Message.Error.Split(";");
                return StatusCode(int.Parse(errorArr[1]), errorArr[0]);
            }
            return Ok(response.Message);
        }
    }
}
