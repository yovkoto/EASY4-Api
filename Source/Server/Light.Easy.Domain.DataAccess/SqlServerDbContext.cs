namespace Light.Easy.Domain.DataAccess
{
    using Light.Easy.Domain.Shared.Interfaces;
    using Microsoft.EntityFrameworkCore;
    using MongoDB.Driver;
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public abstract class SqlServerDbContext : EntityFrameworkContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(this.ConnectionString, sqlOptions => sqlOptions
            .EnableRetryOnFailure(
            maxRetryCount: 10,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null).MigrationsAssembly(this.MigrationsAssembly));
        }

        public override int SaveChanges()
        {
            this.LogInfoToMongo().GetAwaiter().GetResult();
            return base.SaveChanges();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            this.LogInfoToMongo().GetAwaiter().GetResult();

            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            await this.LogInfoToMongo();

            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private async Task LogInfoToMongo()
        {
            try
            {
                MongoUrl url = new MongoUrl(ConnectionStringMongoDb);

                var client = new MongoClient(url);

                var mongoDb = client.GetDatabase(url.DatabaseName);

                var collectionNames = (await mongoDb.ListCollectionNamesAsync()).ToList();

                var mongoEntities = this.ChangeTracker.Entries()
                    .Where(t => t.State == EntityState.Added || t.State == EntityState.Modified || t.State == EntityState.Deleted)
                    .Select(t => new MongoLogEntity() { State = t.State.ToString(), Entity = t.Entity })
                    .ToArray();

                foreach (var mongoEntity in mongoEntities)
                {
                    if (!(mongoEntity is ILogHistory))
                    {
                        continue;
                    }

                    var entityName = mongoEntity.Entity.GetType().Name;

                    if (!collectionNames.Contains(entityName))
                    {
                        await mongoDb.CreateCollectionAsync(entityName);
                    }

                    var collection = mongoDb.GetCollection<MongoLogEntity>(entityName);

                    await collection.InsertOneAsync(mongoEntity);
                }
            }
            catch (Exception e)
            {
                // some type of log v.g.
            }
        }
    }

    public class MongoLogEntity
    {
        public string State { get; set; }
        public object Entity { get; set; }
    }
}