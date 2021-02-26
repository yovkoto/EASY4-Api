using Light.Easy.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Brand.Domain
{
    public class CustomerLogin
    {
        /// <summary>
        /// for otelo and vf it is the msisdn
        /// </summary>
        public string username { get; set; }

        public string password { get; set; }

        public DateTime birthday { get; set; }

        public ECustomerLoginType type { get; set; }
    }
}
