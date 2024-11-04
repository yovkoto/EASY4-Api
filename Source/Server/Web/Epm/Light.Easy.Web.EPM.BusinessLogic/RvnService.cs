namespace Light.Easy.EPM.BusinessLogic
{
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Web.EPM.Abstractions;
    using Light.Easy.Web.EPM.Domain;
    using Microsoft.EntityFrameworkCore;
    using MongoDB.Driver;

    public class RvnService : IRvnService
    {
        private readonly IBusinessRvnRepository businessRvnRepository;
        private readonly IBusinessRvnProductRepository businessRvnProductRepository;
        private readonly IProductRepository productRepository;
        private readonly ICache cache;
        private ContainerCache containerCache;

        public RvnService(
            IBusinessRvnRepository businessRvnRepository,
            IBusinessRvnProductRepository businessRvnProductRepository,
            IProductRepository productRepository,
            ICache cache)
        {
            this.businessRvnRepository = businessRvnRepository;
            this.businessRvnProductRepository = businessRvnProductRepository;
            this.cache = cache;
            this.productRepository = productRepository;
            this.containerCache = new ContainerCache(this.cache);
        }

        public async Task<object> GetData()
        {
            var rvn = (await this.businessRvnRepository.Get()).ToList();

            var products = (await this.businessRvnProductRepository.Get()).ToList();

            var productsEpm = (await this.productRepository.Get()).ToList();

            var mappedProducts = products.Select(item => new BusinessRvnProductDTO
            {
                RvnId = rvn.FirstOrDefault(x => x.Id.ToString() == item.RvnId).RvnId,
                ProductId = productsEpm.FirstOrDefault(x => x.Id == item.ProductId).Key,
                DiscountPercent = item.DiscountPercent,
                Sku = item.Sku,
                MonthlyFee = item.MonthlyFee
            }).ToList();

            return new RvnModel
            {
                Rvn = (await this.businessRvnRepository.Get()).ToList(),
                Products = mappedProducts
            };
        }
    }
}
