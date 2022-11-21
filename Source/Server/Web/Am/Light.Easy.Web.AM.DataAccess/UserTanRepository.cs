namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Text;
    public class UserTanRepository : EntityFrameworkReadWriteRepository<UserTan, DbContext>, IUserTanRepository
    {
        private readonly DbContext dbContext;

        public UserTanRepository(AmDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
