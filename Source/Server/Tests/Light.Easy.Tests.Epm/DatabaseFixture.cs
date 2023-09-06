namespace Light.Easy.Tests.Epm
{
    using AutoMapper;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.Domain;
    using System;
    using System.Collections.Generic;
    using Xunit;

    public class DatabaseFixture : IDisposable
    {
        public DatabaseFixture()
        {
            this.ConfigureAutoMapper();

            this.DbContext = new TestEpmDbContext();
        }

        public void Dispose()
        {
            // ... clean up test data from the database ...
            this.DbContext.Dispose();
        }

        public TestEpmDbContext DbContext { get; private set; }

        private IMapper mapper;

        private void ConfigureAutoMapper()
        {
            this.mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AutoMapperProfile>(); // Use your actual mapping profile class
            }).CreateMapper();

            MappingProfile.MapperInstance = this.mapper;
        }

    }

    [CollectionDefinition("Database collection")]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
        // This class has no code, and is never created. Its purpose is simply
        // to be the place to apply [CollectionDefinition] and all the
        // ICollectionFixture<> interfaces.
    }
}
