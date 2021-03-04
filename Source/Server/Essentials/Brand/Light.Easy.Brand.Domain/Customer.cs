using System.Collections.Generic;

namespace Light.Easy.Brand.Domain
{
    public class Customer
    {
        public string firstname { get; set; }

        public string surname { get; set; }

        public string birthday { get; set; }

        public IEnumerable<Contract> contracts { get; set; }
    }
}
