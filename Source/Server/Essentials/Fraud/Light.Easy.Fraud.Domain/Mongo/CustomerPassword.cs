namespace Light.Easy.Fraud.Domain.Mongo
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class CustomerPassword : IHasCreator, IHasId
    {
        public string Brand { get; set; }

        public string Creator { get; set; }

        public string Msisdn { get; set; }

        public int Counter { get; set; }

        public string Mask { get; set; }

        public object GetId() => this.Creator;
    }

    public class CustomerPasswordMG : EntityMG<CustomerPasswordMG, CustomerPassword>, IMongoBase, IHasId
    {
    }
}
