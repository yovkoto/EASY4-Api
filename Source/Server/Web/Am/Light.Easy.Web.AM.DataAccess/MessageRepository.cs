namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;
    using System.Threading.Tasks;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Security.Principal;
    using Microsoft.Data.SqlClient;
    using System.Collections.Generic;
    using System.Data;
    using System;
    using Amazon.Auth.AccessControlPolicy;
    using System.Linq;

    public class MessageRepository : EntityFrameworkReadWriteRepository<Message, DbContext>, IMessageRepository
    {
        private readonly DbContext dbContext;

        public MessageRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        public async Task<MessageFilterResponse> Filter(MessageFilterCriteria model)
        {
            var sort = model.GetSort();

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@typeId", SqlDbType.Int) { Value = model.TypeId },
                new SqlParameter("@sort", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(sort) ? (object)DBNull.Value : sort },
                new SqlParameter("@start", SqlDbType.Int) { Value = model.Paging.Start },
                new SqlParameter("@pageSize", SqlDbType.Int) { Value = model.Paging.PageSize },
                new SqlParameter("@all", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            MessageFilterResponse res = new MessageFilterResponse()
            {
                Paging = model.Paging
            };

            res.TempSet = await this.dbContext.SqlQueryAsync<TemporaryMessageDbResponse>("exec am.sp_messageFilter @typeId, @sort, @start, @pageSize, @all output", parameters.ToArray());

            res.Paging.All = int.Parse(parameters.First(x => x.Direction == ParameterDirection.Output).Value.ToString());

            return res;
        }

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
