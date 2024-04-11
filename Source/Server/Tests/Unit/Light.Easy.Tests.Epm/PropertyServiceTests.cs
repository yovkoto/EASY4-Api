namespace Light.Easy.Tests.Epm
{
    using AutoMapper;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.Web.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Xunit;

    [Collection("Database collection")]
    public class PropertyServiceTests
    {
        private readonly PropertyService propertyService;
        private readonly IConfiguration configuration;
        private IMapper mapper;
        private readonly TestEpmDbContext epmContext;

        public PropertyServiceTests()
        {
            this.ConfigureAutoMapper();

            this.configuration = ConfigurationHelper.FromJson();

            this.epmContext = new TestEpmDbContext(this.configuration);

            var propertyRepoMock = new PropertyRepository(this.epmContext);

            var productPropRepoMock = new ProductPropertyRepository(this.epmContext);

            this.propertyService = new PropertyService(propertyRepoMock, this.epmContext, productPropRepoMock);
        }

        [Fact]
        public async Task GetAll()
        => Assert.IsType<List<PropertyType>>(await this.propertyService.Get());

        [Fact]
        public async Task GetByKey()
        {
            var prop = new PropertyType { Id = 1 };
            await this.propertyService.Add(prop);

            Assert.IsType<PropertyType>(await this.propertyService.GetByKey(prop.Id));
        }

        [Fact]
        public async Task GetProductPropertyValue()
        {
            var prop = new ProductProperty { Id = 2, ProductId = 812, PropertyId = 9 };
            await this.propertyService.Add(prop);

            Assert.IsType<ProductProperty>(await this.propertyService.GetProductPropertyValue(prop.ProductId, prop.PropertyId));
        }

        [Fact]
        public async Task AddProperty()
        {
            var prop = new ProductProperty { ProductId = 812, PropertyId = 9 };

            await this.propertyService.Add(prop);

            Assert.True(this.epmContext.ProductProperty.Contains(prop));
        }

        [Fact]
        public async Task RemovePropertyByKey()
        {
            var prop = new PropertyType { Id = 3, ParentId = null, Name = "Test" };

            await this.propertyService.Add(prop);

            await this.propertyService.RemoveByKey(prop.Id);

            Assert.False(this.epmContext.PropertyType.Contains(await this.propertyService.GetByKey(prop.Id)));
        }

        [Fact]
        public async Task RemovePropertyWithNullKey_ShouldThrowNullException()
        => await Assert.ThrowsAsync<ArgumentNullException>(() => this.propertyService.RemoveByKey(null));

        [Fact]
        public async Task RemoveProperty()
        {
            var prop = new PropertyType { Id = 4, ParentId = null, Name = "Test" };

            await this.propertyService.Add(prop);
            await this.propertyService.Remove(prop);

            Assert.False(this.epmContext.PropertyType.Contains(prop));
        }

        [Fact]
        public async Task UpdateProperty()
        {
            var prop = new PropertyType { Id = 5, ParentId = null, Name = "Test" };

            await this.propertyService.Add(prop);

            this.epmContext.Entry(prop).State = EntityState.Detached;

            prop.Name = "Updated test";
            await this.propertyService.Update(prop);

            Assert.True(this.epmContext.PropertyType.Contains(prop));
            Assert.Equal("Updated test", prop.Name);
        }

        [Fact]
        public async Task UpdateNullProperty_ShouldThrowNullException()
        {
            var prop = new PropertyType();
            await Assert.ThrowsAsync<ArgumentNullException>(() => this.propertyService.Update(prop));
        }

        [Fact]
        public async Task UpdatePropertyValue()
        {
            var prop = new ProductProperty { Id = 6, ProductId = 812, PropertyId = 9, Value = "Data" };

            await this.propertyService.Add(prop);

            this.epmContext.Entry(prop).State = EntityState.Detached;

            prop.Value = "Updated Data";

            var propMap = MappingProfile.MapperInstance.Map<PropertyDTO>(prop);

            await this.propertyService.UpdatePropertyValue(propMap);

            Assert.True(this.epmContext.ProductProperty.Contains(prop));
            Assert.Equal("Updated Data", prop.Value);
        }

        private void ConfigureAutoMapper()
        {
            this.mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AutoMapperProfile>();
            }).CreateMapper();

            MappingProfile.MapperInstance = this.mapper;
        }
    }
}
