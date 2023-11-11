namespace Light.Easy.Fraud.Domain.Mongo
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Fraud.Domain.Model;
    using MongoDB.Driver;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class CustomerPassword : FraudEntity, IHasCreator, IHasId
    {
        public PasswordMask Mask { get; set; }

        public Block Blocked { get; set; }

        public bool IsBlocked
        {
            get
            {
                if (this.Blocked == null)
                {
                    return false;
                }
                else
                {
                    return this.Blocked.Unitil > DateTime.Now;
                }
            }
        }

        public object GetId() => this.Key;
    }

    public class CustomerPasswordMG : EntityMG<CustomerPasswordMG, CustomerPassword>, IMongoBase, IHasId, IMongoIndexedCollection<CustomerPasswordMG>
    {
        public IEnumerable<CreateIndexModel<CustomerPasswordMG>> GetIndexes()
        {
            var res = new List<CreateIndexModel<CustomerPasswordMG>>();

            res.Add(new CreateIndexModel<CustomerPasswordMG>(
                 new IndexKeysDefinitionBuilder<CustomerPasswordMG>()
                    .Ascending(x => x.Current.Creator),
                 new CreateIndexOptions() { }));

            res.Add(new CreateIndexModel<CustomerPasswordMG>(
                 new IndexKeysDefinitionBuilder<CustomerPasswordMG>()
                    .Ascending(x => x.Current.Creator)
                    .Ascending(x => x.Current.Username)
                    .Ascending(x => x.Current.Brand),
                 new CreateIndexOptions() { }));

            return res;
        }
    }
}
