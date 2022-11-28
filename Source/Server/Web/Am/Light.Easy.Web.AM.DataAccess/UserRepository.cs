namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System.Threading.Tasks;

    public class UserRepository : EntityFrameworkReadWriteRepository<User, DbContext>, IUserRepository
    {
        private readonly DbContext dbContext;

        public UserRepository(AmDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        // User entity will come with a hashed password so we don't need to hash it again here
        public async Task SaveUserPasswordHistory(User user)
        {
            this.dbContext.Add(new UserPasswordHistory
            {
                User = user,
                UserId = user.Id,
                Password = user.Password,
            });

            await this.dbContext.SaveChangesAsync();
        }

        public async Task<bool> PasswordIsRepeated(string passwordHash)
        {
            var context = this.dbContext as AmDbContext;
            return await context.UserPasswordHistory.AnyAsync(h => h.Password == passwordHash);
        }
    }
}
