namespace TestData.DTO
{
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    [Mock(Address = "addresses", IsContainer = true)]
    public class Addresses
    {
        public Light.Easy.Domain.Shared.Models.Address Jens { get { return MockObject.Get<Addresses, Address>(nameof(this.Jens)); } }
    }
}
