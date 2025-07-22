namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class PortalAccessRulesRepository : EntityFrameworkReadWriteRepository<PortalAccessRules, DbContext>, IPortalAccessRulesRepository
    {
        private readonly DbContext dbContext;

        public PortalAccessRulesRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task<LinqFilterResponse> LinqFilter(PortalFilterCriteria model)
        {
            AmDbContext dbContext = this.dbContext as AmDbContext;

            var query = dbContext.PortalAccessRules
                .Where(x => x.Id.ToString().Contains(model.Needle ?? string.Empty));

            var all = await query.CountAsync();

            model.Paging.All = all;

            var result = new LinqFilterResponse
            {
                Data = new List<ILinqFilterResponseModel>(),
                Paging = new Pagination { All = model.Paging.All, PageSize = model.Paging.PageSize, Start = model.Paging.Start },
            };

            if (model.Paging.Start == 0)
            {
                model.Paging.Start = 1;
            }

            if (model.Sort == null || !model.Sort.Any())
            {
                await query
                    .Skip(model.Paging.Start - 1)
                    .Take(model.Paging.PageSize)
                    .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqPortalAccessFilterModel>(x)));
            }
            else
            {
                // Sorting
                var sort = model.Sort.First();

                IOrderedQueryable<PortalAccessRules> final = this.GetOrderedQuery(query, sort, true);

                for (int i = 1; i < model.Sort.Count(); i++)
                {
                    sort = model.Sort.ElementAt(i);
                    final = this.GetOrderedQuery(final, sort);
                }

                await final
                    .Skip(model.Paging.Start - 1)
                    .Take(model.Paging.PageSize)
                    .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqPortalAccessFilterModel>(x)));
            }

            return result;
        }

        private IOrderedQueryable<PortalAccessRules> GetOrderedQuery(IQueryable<PortalAccessRules> query, Sort sort, bool mainSort = false)
        {
            switch (sort.Column.ToLower())
            {
                case "hourFrom":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.HourFrom)
                            : query.OrderBy(x => x.HourFrom);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<PortalAccessRules>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.HourFrom)
                            : orderedQuery.ThenBy(x => x.HourFrom);
                    }

                case "hourTo":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.HourTo)
                            : query.OrderBy(x => x.HourTo);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<PortalAccessRules>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.HourTo)
                            : orderedQuery.ThenBy(x => x.HourTo);
                    }

                case "dateFrom":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.DateFrom)
                            : query.OrderBy(x => x.DateFrom);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<PortalAccessRules>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.DateFrom)
                            : orderedQuery.ThenBy(x => x.DateFrom);
                    }

                case "dateTo":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.DateTo)
                            : query.OrderBy(x => x.DateTo);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<PortalAccessRules>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.DateTo)
                            : orderedQuery.ThenBy(x => x.DateTo);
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
                        var orderedQuery = query as IOrderedQueryable<PortalAccessRules>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Id)
                            : orderedQuery.ThenBy(x => x.Id);
                    }
            }
        }
    }
}
