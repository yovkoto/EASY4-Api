namespace DemoData.DTO
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using TestData;
    using TestData.DTO;

    [Mock(Address = "base", IsContainer = true)]
    public class Root
    {
        public static Customers Customers { get { return MockObject.Get<Customers>(); } }

        public static Addresses Addresses { get { return MockObject.Get<Addresses>(); } }
    }
}
