namespace Light.Easy.EPM.BusinessLogic
{
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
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
        private readonly ICache cache;
        private ContainerCache containerCache;

        public RvnService(
            IBusinessRvnRepository businessRvnRepository,
            IBusinessRvnProductRepository businessRvnProductRepository,
            ICache cache)
        {
            this.businessRvnRepository = businessRvnRepository;
            this.businessRvnProductRepository = businessRvnProductRepository;
            this.cache = cache;
            this.containerCache = new ContainerCache(this.cache);
        }

        public async Task<RvnModel> GetData()
        {
            return new RvnModel
            {
                Rvn = (await this.businessRvnRepository.Get()).ToList(),
                Products = (await this.businessRvnProductRepository.Get()).ToList(),
            };
        }
    }
}
