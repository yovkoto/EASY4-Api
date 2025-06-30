namespace TestData
{
    using System;

    public class MockAttribute : Attribute
    {
        public string Address { get; set; }

        public bool IsContainer { get; set; }
    }
}
