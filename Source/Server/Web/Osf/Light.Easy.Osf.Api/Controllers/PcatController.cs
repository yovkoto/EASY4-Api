namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    public class PcatController : ApiController
    {
        private readonly IJsonDataService jsonDataService;

        public PcatController(IJsonDataService jsonDataService)
        {
            this.jsonDataService = jsonDataService;
        }

        [HttpGet]
        [Route("product/{id}")]
        public async Task<IActionResult> GetProduct(string id)
        {
            var product = await this.jsonDataService.GetProduct(id);

            return product switch
            {
                null => this.NotFound(),
                _ => this.Ok(product)
            };
        }

        [HttpGet(nameof(GetAllProducts))]
        public async Task<IActionResult> GetAllProducts()
            => this.Ok(await this.jsonDataService.GetAllProducts());
    }
}