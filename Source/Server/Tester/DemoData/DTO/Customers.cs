namespace DemoData.DTO
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Models.DTO.Booking;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Text;
    using TestData;

    [Mock(Address = "/customers", IsContainer = true)]
    public class Customers
    {
        public Vodafone Vf { get { return MockObject.Get<Vodafone>(); } }

        public Otelo Otelo { get { return MockObject.Get<Otelo>(); } }
    }

    [Mock(Address = "/customers/vf", IsContainer = true)]
    public class Vodafone
    {
        [Mock(Address = "jens")]
        public CustomerDTO Jens { get { return MockObject.Get<Vodafone, CustomerDTO>(nameof(this.Jens)); } }

        [Mock(Address = "jens")]
        public CustomerDTO Heddenhausen { get { return MockObject.Get<Vodafone, CustomerDTO>(nameof(this.Heddenhausen)); } }
    }

    [Mock(Address = "/customers/otelo", IsContainer = true)]
    public class Otelo
    {
        [Mock(Address = "freddy")]
        public CustomerDTO Freddy { get { return MockObject.Get<Otelo, CustomerDTO>(nameof(this.Freddy)); } }
    }
}