namespace TestData
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class MockAttribute : Attribute
    {
        public string Address { get; set; }

        public bool IsContainer { get; set; }
    }
}
