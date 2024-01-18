namespace Light.Easy.Osf.Domain.Entities.Nba
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MongoDB.Driver;

    public class RankedNbaResult : MongoBase, IMongoIndexedCollection<RankedNbaResult>
    {
        public string CustomerId { get; set; }

        public string ContainerName { get; set; }

        public string Channel { get; set; }

        public string Direction { get; set; }

        public string Name { get; set; }

        public string Issue { get; set; }

        public string Group { get; set; }

        public string CampaignId { get; set; }

        public string InteractionId { get; set; }

        public int ComissionPoints { get; set; }

        public string Void { get; set; }

        public string NBAOfferID { get; set; }

        public OriginAccount OriginAccount { get; set; }

        public IEnumerable<CreateIndexModel<RankedNbaResult>> GetIndexes()
        {
            var res = new List<CreateIndexModel<RankedNbaResult>>
            {
                new CreateIndexModel<RankedNbaResult>(
                 new IndexKeysDefinitionBuilder<RankedNbaResult>()
                    .Ascending(x => x.Name),
                 new CreateIndexOptions() { }),

                new CreateIndexModel<RankedNbaResult>(
                 new IndexKeysDefinitionBuilder<RankedNbaResult>()
                    .Ascending(x => x.CustomerId),
                 new CreateIndexOptions() { }),

                new CreateIndexModel<RankedNbaResult>(
                 new IndexKeysDefinitionBuilder<RankedNbaResult>()
                    .Ascending(x => x.Timestamp),
                 new CreateIndexOptions() { }),

                new CreateIndexModel<RankedNbaResult>(
                 new IndexKeysDefinitionBuilder<RankedNbaResult>()
                    .Ascending(x => x.Void),
                 new CreateIndexOptions() { })
            };

            return res;
        }
    }
}
