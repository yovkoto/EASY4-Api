namespace Light.Easy.Brand.Domain
{
    using System.Collections.Generic;

    public class Customer
    {
        public string firstname { get; set; }

        public string surname { get; set; }

        public string birthday { get; set; }

        public IEnumerable<Contract> contracts { get; set; }
    }
}
