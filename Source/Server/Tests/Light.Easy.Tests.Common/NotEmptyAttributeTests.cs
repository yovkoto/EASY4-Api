namespace Light.Easy.Tests.Common
{
    using Light.Easy.Domain.Shared.Attributes;
    using System;
    using Xunit;

    public class NotEmptyAttributeTests
    {
        private readonly NotEmptyAttribute notEmptyAttribute;

        public NotEmptyAttributeTests()
        {
            this.notEmptyAttribute = new NotEmptyAttribute();
        }

        [Fact]
        public void IsValid_NullableGuid_ReturnsFalse()
        {
            Guid? guid = Guid.Empty;
            Assert.False(this.notEmptyAttribute.IsValid(guid));
        }

        [Fact]
        public void IsValid_NullableDateTime_ReturnsTrue()
        {
            DateTime? guid = DateTime.Now;
            Assert.True(this.notEmptyAttribute.IsValid(guid));
        }

    }
}
