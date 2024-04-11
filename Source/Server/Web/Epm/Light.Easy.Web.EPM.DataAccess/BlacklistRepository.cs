namespace Light.Easy.Web.EPM.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.EPM.Abstractions;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.EPM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;

    public class BlacklistRepository : EntityFrameworkReadWriteRepository<Blacklist, DbContext>, IBlacklistRepository
    {

        private readonly DbContext dbContext;

        public BlacklistRepository(EpmDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public Blacklist Create (Blacklist entity)
        {
            this.dbContext.Add<Blacklist>(entity);
            this.dbContext.SaveChanges();

            return entity;
        }

        public async Task<Blacklist> UpdateItem (Blacklist entity)
        {
            EpmDbContext dbContext = this.dbContext as EpmDbContext;

            var existing = await dbContext.Blacklists.FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (existing == null)
            {
                throw new ArgumentNullException("Blacklist item does not exist!");
            }
            existing.Key = entity.Key;
            existing.BrandId = entity.BrandId;
            existing.TypeId = entity.TypeId;

            await this.dbContext.SaveChangesAsync();

            return entity;
        }

        public async Task<Blacklist> DeleteItem(string id)
        {
            EpmDbContext dbContext = this.dbContext as EpmDbContext;

            var existing = await dbContext.Blacklists.FirstOrDefaultAsync(x => x.Id == int.Parse(id));

            if (existing == null)
            {
                throw new ArgumentNullException("Blacklist item does not exist!");
            }
            dbContext.Remove<Blacklist>(existing);

            await this.dbContext.SaveChangesAsync();

            return existing;
        }

        public Blacklist Deserialize(object serialized) => throw new NotImplementedException();

        public Task<Blacklist> GetCachedAsync(string key) => throw new NotImplementedException();

        public object Serialize(Blacklist obj) => throw new NotImplementedException();

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task<LinqFilterResponse> LinqFilter(BlacklistFilterCriteria model)
        {
            EpmDbContext dbContext = this.dbContext as EpmDbContext;

            var query = dbContext.Blacklists
                .Where(b => b.Key.Contains(model.Needle ?? string.Empty)
                    && (model.BrandId == null || b.BrandId == model.BrandId))
                .OrderBy(b => b.Id);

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
                     .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqBlacklistFilterModel>(x)));
            }
            else
            {
                // Sorting
                var sort = model.Sort.First();

                IOrderedQueryable<Blacklist> final = this.GetOrderedQuery(query, sort, true);

                for (int i = 1; i < model.Sort.Count(); i++)
                {
                    sort = model.Sort.ElementAt(i);
                    final = this.GetOrderedQuery(final, sort);
                }

                await final
                    .Skip(model.Paging.Start - 1)
                    .Take(model.Paging.PageSize)
                    .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqBlacklistFilterModel>(x)));
            }

            return result;
        }

        private IOrderedQueryable<Blacklist> GetOrderedQuery(IQueryable<Blacklist> query, Sort sort, bool mainSort = false)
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
                        var orderedQuery = query as IOrderedQueryable<Blacklist>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.BrandId)
                            : orderedQuery.ThenBy(x => x.BrandId);
                    }

                case "id":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.Id)
                            : query.OrderBy(x => x.Id);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<Blacklist>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Id)
                            : orderedQuery.ThenBy(x => x.Id);
                    }

                case "typeId":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.TypeId)
                            : query.OrderBy(x => x.TypeId);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<Blacklist>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.TypeId)
                            : orderedQuery.ThenBy(x => x.TypeId);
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
                        var orderedQuery = query as IOrderedQueryable<Blacklist>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Id)
                            : orderedQuery.ThenBy(x => x.Id);
                    }
            }
        }
    }
}