namespace Light.Easy.Osf.Domain.Entities.Nba
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MongoDB.Driver;

    public class NbaAnswer : MongoBase, IMongoIndexedCollection<NbaAnswer>
    {
        public string Group { get; set; }

        public string Issue { get; set; }

        public string InteractionId { get; set; }

        public double Priority { get; set; }

        public string Channel { get; set; }

        public string Label { get; set; }

        public string CustomerId { get; set; }

        public string Direction { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }

        public string NbaOfferId { get; set; }

        public string CampaignId { get; set; }

        public int CommissionPoints { get; set; }

        public string CommunicationAvailable { get; set; }

        public string ChannelRemarks { get; set; }

        public NbaAccountInfo OriginAccount { get; set; }

        public List<NbaPackage> Packages { get; set; }

        public IEnumerable<CreateIndexModel<NbaAnswer>> GetIndexes()
        {
            var res = new List<CreateIndexModel<NbaAnswer>>
            {
                new CreateIndexModel<NbaAnswer>(
                 new IndexKeysDefinitionBuilder<NbaAnswer>()
                    .Ascending(x => x.Name),
                 new CreateIndexOptions() { }),

                new CreateIndexModel<NbaAnswer>(
                 new IndexKeysDefinitionBuilder<NbaAnswer>()
                    .Ascending(x => x.CustomerId),
                 new CreateIndexOptions() { }),

                new CreateIndexModel<NbaAnswer>(
                 new IndexKeysDefinitionBuilder<NbaAnswer>()
                    .Ascending(x => x.Timestamp),
                 new CreateIndexOptions() { }),

                new CreateIndexModel<NbaAnswer>(
                 new IndexKeysDefinitionBuilder<NbaAnswer>()
                    .Ascending(x => x.NbaOfferId),
                 new CreateIndexOptions() { })
            };

            return res;
        }
    }
}
