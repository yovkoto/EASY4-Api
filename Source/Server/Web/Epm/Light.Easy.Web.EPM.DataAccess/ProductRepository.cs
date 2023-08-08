namespace Light.Easy.Web.EPM.DataAccess
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;
    using MongoDB.Driver.Linq;

    public class ProductRepository : BaseKeyableActiveRedisReadWriteRepo<Product, string, DbContext>, IProductRepository
    {
        private readonly DbContext dbContext;
        private readonly ICache cache;

        public ProductRepository(EpmDbContext dbContext, ICache cache)
            : base()
        {
            this.dbContext = dbContext;
            this.cache = cache;
        }

        protected override DbContext GetDbContext() => this.dbContext;

        protected override ICache GetCacheContext() => this.cache;

        public async Task<IEnumerable<Brand>> GetBrands()
        {
            EpmDbContext dbContext = this.dbContext as EpmDbContext;

            return await dbContext.Brand.ToListAsync();
        }

        public async Task<LinqFilterResponse> LinqFilter(ProductFilterCriteria model)
        {
            EpmDbContext dbContext = this.dbContext as EpmDbContext;

            var query = dbContext.Products
                .Where(p => p.Name.Contains(model.Needle ?? string.Empty)
                    && (model.BrandId == (int)EBrandType.undefined || p.BrandId == model.BrandId))
                .Include(p => p.Brand)
                .OrderBy(p => p.BrandId);

            var all = await query.CountAsync();

            model.Paging.All = all;

            var result = new LinqFilterResponse
            {
                Data = new List<ILinqFilterResponseModel>(),
                Paging = new Pagination { All = model.Paging.All, PageSize = model.Paging.PageSize, Start = model.Paging.Start }
            };

            if (model.Paging.Start == 0)
            {
                model.Paging.Start = 1;
            }

            if (model.Sort == null || !model.Sort.Any())
            {
                // No sorting
                await query
                     .Skip(model.Paging.Start - 1)
                     .Take(model.Paging.PageSize)
                     .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqProductFilterModel>(x)));
            }
            else
            {
                // Sorting
                var sort = model.Sort.First();

                IOrderedQueryable<Product> final = this.GetOrderedQuery(query, sort, true);

                for (int i = 1; i < model.Sort.Count(); i++)
                {
                    sort = model.Sort.ElementAt(i);
                    final = this.GetOrderedQuery(final, sort);
                }

                await final
                    .Skip(model.Paging.Start - 1)
                    .Take(model.Paging.PageSize)
                    .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqProductFilterModel>(x)));
            }

            return result;
        }

        private IOrderedQueryable<Product> GetOrderedQuery(IQueryable<Product> query, Sort sort, bool mainSort = false)
        {
            switch (sort.Column.ToLower())
            {
                case "brandid":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.BrandId)
                            : query.OrderBy(x => x.BrandId);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<Product>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.BrandId)
                            : orderedQuery.ThenBy(x => x.BrandId);
                    }

                default:
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.Id)
                            : query.OrderBy(x => x.Id);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<Product>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Id)
                            : orderedQuery.ThenBy(x => x.Id);
                    }
            }
        }
    }
}
