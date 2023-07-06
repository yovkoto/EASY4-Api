namespace Light.Easy.Web.Am.DataAccess
{
    using Light.Easy.Domain.Data;
    using System.Linq;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using System.Threading.Tasks;
    using Light.Easy.Web.Am.Domain.Filter;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using Light.Easy.Domain.Common;
    using System;
    using Light.Easy.Domain.Data.DTO;
    using Microsoft.AspNetCore.Http;

    public class AccountPropertiesRepository : EntityFrameworkReadWriteRepository<AccountProperties, DbContext>, IAccountPropertiesRepository
    {
        private readonly DbContext dbContext;

        public AccountPropertiesRepository(AmDbContext dbContext, IHttpContextAccessor httpContext) : base(httpContext) => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
