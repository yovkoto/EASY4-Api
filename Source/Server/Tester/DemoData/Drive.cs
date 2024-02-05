namespace DemoData
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Drive
    {
        public dynamic Data { get; set; }

        public Drive()  
        { 
            this.Data.Customer = new Customer();
        }

        public class Customer : DriveBase
        {
            [DirveSource()]
            public object Default { get; set; }
        }
    }

    public class DriveBase
    {
        public static string Base { get; set; }

        void Test()
        {
            var d = new Drive();

            var val = d.Data.Sex;
        }
    }

    public class DirveSourceAttribute : Attribute
    { 
        public Type Type { get; set; }
    }
}
