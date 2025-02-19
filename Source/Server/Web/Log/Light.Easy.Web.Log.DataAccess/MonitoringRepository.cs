namespace Light.Easy.Web.Log.DataAccess
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Filter;
    using Microsoft.EntityFrameworkCore;

    public class MonitoringRepository : EntityFrameworkReadWriteRepository<MonitoringEntity, LogDbContext>, IMonitoringRepository
    {
        private readonly LogDbContext dbContext;

        public MonitoringRepository(LogDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override LogDbContext GetDbContext() => this.dbContext;

        public async Task<List<string>> GetContainers()
        {
            var containers = await this.dbContext.Monitoring
                     .Select(x => x.Container)
                     .Where(x => x != null)
                     .Distinct()
                     .ToListAsync();

            return containers;
        }

        public List<MonitoringStatusType> GetMonitoringStatuses() => this.dbContext.MonitoringStatuses.ToList();

        public List<MonitoringType> GetMonitoringTypes() => this.dbContext.MonitoringTypes.ToList();

        public async Task<LinqFilterResponse> LinqFilter(MonitoringLogsFilterCriteria model)
        {
            var query = this.dbContext.Monitoring
    .Where(p => (p.Text.Contains(model.Needle ?? string.Empty) || p.Code.Contains(model.Needle ?? string.Empty))
        && ((string.IsNullOrEmpty(model.Container) || model.Container == "Alle" || p.Container == model.Container)
        && (model.Status == (int)EMonitoringStatus.Undefined || p.Status == model.Status)
        && (model.Type == (int)EMonitoringType.Undefined || p.Type == model.Type)))
    .OrderBy(p => p.Id);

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
                await query
                    .Skip(model.Paging.Start - 1)
                    .Take(model.Paging.PageSize)
                    .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqMonitoringLogsFilterModel>(x)));
            }
            else
            {
                // Sorting
                var sort = model.Sort.First();

                IOrderedQueryable<MonitoringEntity> final = this.GetOrderedQuery(query, sort, true);

                for (int i = 1; i < model.Sort.Count(); i++)
                {
                    sort = model.Sort.ElementAt(i);
                    final = this.GetOrderedQuery(final, sort);
                }

                await final
                    .Skip(model.Paging.Start - 1)
                    .Take(model.Paging.PageSize)
                    .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqMonitoringLogsFilterModel>(x)));
            }

            return result;
        }

        private IOrderedQueryable<MonitoringEntity> GetOrderedQuery(IQueryable<MonitoringEntity> query, Sort sort, bool mainSort = false)
        {
            switch (sort.Column.ToLower())
            {
                case "text":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.Text)
                            : query.OrderBy(x => x.Text);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<MonitoringEntity>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Text)
                            : orderedQuery.ThenBy(x => x.Text);
                    }

                case "code":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.Code)
                            : query.OrderBy(x => x.Code);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<MonitoringEntity>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Code)
                            : orderedQuery.ThenBy(x => x.Code);
                    }

                case "status":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.Status)
                            : query.OrderBy(x => x.Status);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<MonitoringEntity>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Status)
                            : orderedQuery.ThenBy(x => x.Status);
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
                        var orderedQuery = query as IOrderedQueryable<MonitoringEntity>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Id)
                            : orderedQuery.ThenBy(x => x.Id);
                    }
            }
        }
    }
}
