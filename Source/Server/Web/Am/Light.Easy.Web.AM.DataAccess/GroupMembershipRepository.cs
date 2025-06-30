namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Threading.Tasks;

    public class GroupMembershipRepository : EntityFrameworkReadWriteRepository<GroupMembership, DbContext>, IGroupMembershipRepository
    {
        private readonly DbContext dbContext;

        public GroupMembershipRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        public async Task<GroupMembershipFilterResponse> Filter(GroupMembershipFilterCriteria model)
        {
            var sort = model.GetSort();

            List<SqlParameter> par = new List<SqlParameter>()
            {
                new SqlParameter("@needle", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(model.Needle) ? (object)DBNull.Value : model.Needle },
                new SqlParameter("@groupId", SqlDbType.Int) { Value = model.GroupId },
                new SqlParameter("@sort", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(sort) ? (object)DBNull.Value : sort },
                new SqlParameter("@start", SqlDbType.Int) { Value = model.Paging.Start },
                new SqlParameter("@pageSize", SqlDbType.Int) { Value = model.Paging.PageSize },
                new SqlParameter("@all", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            GroupMembershipFilterResponse res = new GroupMembershipFilterResponse()
            {
                Paging = model.Paging
            };

            res.TempSet = await this.dbContext.SqlQueryAsync<GroupMembershipFit>("exec am.sp_groupMembershipFilter  @needle, @groupId, @sort, @start, @pageSize, @all output", par.ToArray());

            res.Paging.All = int.Parse(par.First(x => x.Direction == ParameterDirection.Output).Value.ToString());

            return res;
        }

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
