namespace Light.Easy.Domain.DataAccess
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.JsonResolvers;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.ChangeTracking;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public abstract class SqlServerDbContext : EntityFrameworkContext
    {
        private JsonSerializerSettings jsonSettings = new JsonSerializerSettings
        {
            ContractResolver = new MongoLogResolver(),
        };

        public SqlServerDbContext()
        {
        }

        public SqlServerDbContext(IConfiguration configuration)
        {
            this.Configuration = configuration;

            this.MongoService = new MongoService(configuration);
        }

        protected IConfiguration Configuration { get; set; }

        protected IMongoService MongoService { get; private set; }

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
            var entities = this.GetEntities();
            var result = base.SaveChanges();
            this.LogInfoToMongo(entities).GetAwaiter().GetResult();
            return result;
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            var entities = this.GetEntities();
            var result = base.SaveChanges(acceptAllChangesOnSuccess);
            this.LogInfoToMongo(entities).GetAwaiter().GetResult();
            return result;
        }

        public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            var entities = this.GetEntities();
            var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
            await this.LogInfoToMongo(entities);
            return result;
        }

        private MongoLogEntityWrapper[] GetEntities()
        {
            return this.ChangeTracker.Entries()
                                .Where(t => t.State == EntityState.Added || t.State == EntityState.Modified || t.State == EntityState.Deleted)
                                .Where(t => t.Entity is ILogHistory || t.Entity is ILogModifiedOnly)
                                .Select(t => new MongoLogEntityWrapper
                                {
                                    EntityName = t.Entity.GetType().Name,
                                    Entity = new MongoLogEntity()
                                    {
                                        Timestamp = DateTime.Now,
                                        Key = (t.Entity as IEntity).GetKey(),
                                        Username = (t.Entity is IEntityChangedBy) ? (t.Entity as IEntityChangedBy).ChangedBy : null,
                                        State = t.State.ToString(),
                                        Type = t.Entity.GetType().ToString(),
                                        EntityData = JsonConvert.SerializeObject(t.Entity is ILogModifiedOnly ? this.CloneEntityWithModifiedProperties(t.Entity, t.OriginalValues, t.CurrentValues) : t.Entity, this.jsonSettings),
                                    },
                                })
                                .ToArray();
        }

        private object CloneEntityWithModifiedProperties(object entityEntry, PropertyValues originalValues, PropertyValues currentValues)
        {
            var entityType = entityEntry.GetType();
            var result = new Dictionary<string, dynamic>();
            var properties = entityType.GetProperties();

            foreach (var property in properties)
            {
                try
                {
                    var originalValue = originalValues[property.Name];
                    var currentValue = currentValues[property.Name];

                    if (!Equals(originalValue, currentValue))
                    {
                        result.Add(property.Name, currentValue);
                    }

                    if (property.Name == "Id" || property.Name == "ChangedByUsername") // so we can use it later for a search criteria
                    {
                        result.Add(property.Name, currentValue);
                    }
                }
                catch (Exception)
                {
                    continue;
                }
            }

            return result;
        }

        private async Task LogInfoToMongo(MongoLogEntityWrapper[] mongoEntities)
        {
            if (this.MongoService != null)
            {
                await this.MongoService.Log(mongoEntities);
            }
        }
    }
}
