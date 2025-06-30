namespace Light.Easy.Shop.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Shop.Abstractions;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.Filter;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading.Tasks;

    public class OrderRepository : EntityFrameworkReadWriteRepository<Order, DbContext>, IOrderRepository
    {
        private readonly DbContext dbContext;

        public OrderRepository(ShopDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task<OrderFilterResponse> Filter(IPrincipal principal, OrderFilterCriteria model)
        {
            var sort = model.GetSort();

            List<SqlParameter> par = new List<SqlParameter>()
            {
                new SqlParameter("@user", SqlDbType.VarChar) { Value = principal.Identity.Name },
                new SqlParameter("@needle", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(model.Needle) ? (object)DBNull.Value : model.Needle },
                new SqlParameter("@status", SqlDbType.Int) { Value = model.StatusId },
                new SqlParameter("@start", SqlDbType.Int) { Value = model.Paging.Start },
                new SqlParameter("@pageSize", SqlDbType.Int) { Value = model.Paging.PageSize },
                new SqlParameter("@sort", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(sort) ? (object)DBNull.Value : sort },
                new SqlParameter("@region", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(model.RegionId) ? (object)DBNull.Value : model.RegionId },
                new SqlParameter("@all", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            OrderFilterResponse res = new OrderFilterResponse()
            {
                Paging = model.Paging
            };

            res.TempSet = await this.dbContext.SqlQueryAsync<OrderFit>("exec shop.sp_orderFilter @user, @needle, @status, @start, @pageSize, @sort, @region, @all output", par.ToArray());
            res.Paging.All = int.Parse(par.Where(x => x.Direction == ParameterDirection.Output).First().Value.ToString());

            return res;
        }
    }
}