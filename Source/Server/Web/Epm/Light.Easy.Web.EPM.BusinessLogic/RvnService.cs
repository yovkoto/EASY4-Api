namespace Light.Easy.EPM.BusinessLogic
{
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.EPM.DataAccess.Abstractions;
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
        }

        public async Task<object> GetData()
        {
            var rvn = (await this.businessRvnRepository.Get()).ToList();

            var products = (await this.businessRvnProductRepository.Get()).ToList();

            var productsEpm = (await this.productRepository.Get()).ToList();

            var mappedProducts = products
                .Join(productsEpm, s => s.ProductId, p => p.Id, (s, p) => new { S = s, P = p })
                .Join(rvn, s => s.S.RvnId, r => r.Id.ToString(), (s, r) => new { S = s.S, P = s.P, R = r })
                .Select(x => new BusinessRvnProductDTO()
                {
                    RvnKey = x.R.RvnKey,
                    RvnId = x.S.RvnId,
                    OsfKey = x.P.OsfKey,
                    ProductId = x.P.Key,
                    DiscountPercent = x.S.DiscountPercent,
                    Sku = x.S.Sku,
                    MonthlyFee = x.S.MonthlyFee
                }).ToList();

            return new RvnModel
            {
                Rvn = (await this.businessRvnRepository.Get()).ToList(),
                Products = mappedProducts
            };
        }
    }
}
