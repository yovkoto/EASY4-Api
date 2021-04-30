namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    public class PcatController : ControllerBase
    {
        private readonly IJsonDataService jsonDataService;

        public PcatController(IJsonDataService jsonDataService)
        {
            this.jsonDataService = jsonDataService;
        }

        //pcat/product/{id}
        //pcat/promotion/{id}

        [HttpGet(nameof(GetVersion))]
        public async Task GetVersion(string id)
        {
            throw new NotImplementedException(nameof(GetVersion));
        }

        [HttpGet(nameof(GetAllVersions))]
        public async Task GetAllVersions()
        {
            throw new NotImplementedException(nameof(GetAllVersions));
        }

        [HttpGet(nameof(GetCategory))]
        public async Task GetCategory(string id)
        {
            throw new NotImplementedException(nameof(GetCategory));
        }

        [HttpGet(nameof(GetAllCategories))]
        public async Task GetAllCategories()
        {
            throw new NotImplementedException(nameof(GetAllCategories));
        }

        [HttpGet(nameof(GetProduct))]
        public async Task<IActionResult> GetProduct(string sku)
        {
            var product = await this.jsonDataService.GetProduct(sku);

            return product switch
            {
                null => this.NotFound(),
                _ => this.Ok(product)
            };
        }

        [HttpGet(nameof(GetAllProducts))]
        public async Task<IActionResult> GetAllProducts()
            => this.Ok(await this.jsonDataService.GetAllProducts());

        [HttpGet(nameof(GetCompatibility))]
        public async Task GetCompatibility(string id)
        {
            throw new NotImplementedException(nameof(GetCompatibility));
        }

        [HttpGet(nameof(GetAllCompatibilities))]
        public async Task GetAllCompatibilities()
        {
            throw new NotImplementedException(nameof(GetAllCompatibilities));
        }

        [HttpGet(nameof(GetMixmatch))]
        public async Task GetMixmatch(string id)
        {
            throw new NotImplementedException(nameof(GetMixmatch));
        }

        [HttpGet(nameof(GetAllMixmatches))]
        public async Task GetAllMixmatches()
        {
            throw new NotImplementedException(nameof(GetAllMixmatches));
        }

        [HttpGet(nameof(GetPromotion))]
        public async Task GetPromotion(string id)
        {
            throw new NotImplementedException(nameof(GetPromotion));
        }

        [HttpGet(nameof(GetAllPromotions))]
        public async Task GetAllPromotions()
        {
            throw new NotImplementedException(nameof(GetAllPromotions));
        }
    }
}