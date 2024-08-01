namespace Light.Easy.Web.AM.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;

    public class GroupRepository : EntityFrameworkReadWriteRepository<Group, DbContext>, IGroupRepository
    {
        private readonly DbContext dbContext;

        public GroupRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        public async Task<LinqFilterResponse> LinqFilter(GroupFilterCriteria model)
        {
            AmDbContext dbContext = this.dbContext as AmDbContext;

            var query = dbContext.Groups
                .Where(b => b.Name.Contains(model.Needle ?? string.Empty)
                    && (model.TypeId == null || b.TypeId == model.TypeId))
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
                     .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqGroupFilterModel>(x)));
            }
            else
            {
                // Sorting
                var sort = model.Sort.First();

                IOrderedQueryable<Group> final = this.GetOrderedQuery(query, sort, true);

                for (int i = 1; i < model.Sort.Count(); i++)
                {
                    sort = model.Sort.ElementAt(i);
                    final = this.GetOrderedQuery(final, sort);
                }

                await final
                    .Skip(model.Paging.Start - 1)
                    .Take(model.Paging.PageSize)
                    .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqGroupFilterModel>(x)));
            }

            return result;
        }

        private IOrderedQueryable<Group> GetOrderedQuery(IQueryable<Group> query, Sort sort, bool mainSort = false)
        {
            switch (sort.Column.ToLower())
            {
                case "name":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.Name)
                            : query.OrderBy(x => x.Name);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<Group>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Name)
                            : orderedQuery.ThenBy(x => x.Name);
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
                        var orderedQuery = query as IOrderedQueryable<Group>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Id)
                            : orderedQuery.ThenBy(x => x.Id);
                    }

                case "applicationId":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.ApplicationId)
                            : query.OrderBy(x => x.ApplicationId);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<Group>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.ApplicationId)
                            : orderedQuery.ThenBy(x => x.ApplicationId);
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
                        var orderedQuery = query as IOrderedQueryable<Group>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Id)
                            : orderedQuery.ThenBy(x => x.Id);
                    }
            }
        }

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
