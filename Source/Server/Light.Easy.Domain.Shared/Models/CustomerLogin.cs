namespace Light.Easy.Domain.Shared.Models
{
    using System;
    using Light.Easy.Domain.Common.Enums;

    public class CustomerLogin
    {
        /// <summary>
        /// for otelo and vf it is the msisdn
        /// </summary>
        public string username { get; set; }

        public string password { get; set; }

        public DateTime? birthday { get; set; }

        public ECustomerLoginType type { get; set; }

        public string customerId { get; set; }
    }
}
