namespace Light.Easy.Osf.Domain.getNBAModels
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Osf.Domain.GetNBAModels;
    using MongoDB.Bson.Serialization.Attributes;
    using MongoDB.Bson;
    using MongoDB.Driver;
    using System.Collections.Generic;

    public class GetNBAResponseModelError
    {
        public string Error { get; set; }

        public int Code { get; set; }
    }

    public class GetNBAResponseModel
    {
        public string Status { get; set; }

        public string Message { get; set; }

        public List<RankedResult> RankedResults { get; set; }

        public GetNBAResponseModelError GetNBAResponseModelError { get; set; }
    }

    public class CategoryNBA
    {
        public string Key { get; set; }
        public List<GetNbaResponseModelModified> Nbas { get; set; }
    }

    public class GetNbaResponseModelModified
    {
        public string NbaId { get; set; }

        public string Product { get; set; }

        public string Sub { get; set; }

        public List<string> Services { get; set; }

        public string Title { get; set; }

        public string UiHint { get; set; }

        public int Category { get; set; }

        public string CampCode { get; set; }

        public string BrandKey { get; set; }

        public string CatKey { get; set; }

        public GetNbaCrossSellProductFamily ProductFamilyIdsAndNames { get; set; }
    }

    public class RankedResult : MongoBase, IMongoIndexedCollection<RankedResult>
    {
        public string Group { get; set; }

        public string Issue { get; set; }

        public string InteractionID { get; set; }

        public OriginAccount OriginAccount { get; set; }

        public float Priority { get; set; }

        public string Channel { get; set; }

        public string Label { get; set; }

        public string CustomerID { get; set; }

        public string Direction { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }

        public string NBAOfferID { get; set; }

        public string CampaignID { get; set; }

        public List<Package> Packages { get; set; }

        public int CommissionPoints { get; set; }

        public string ChannelRemarks { get; set; }

        public string Msisdn { get; set; }

        public string Void { get; set; }

        public IEnumerable<CreateIndexModel<RankedResult>> GetIndexes()
        {
            var res = new List<CreateIndexModel<RankedResult>>
            {
                new CreateIndexModel<RankedResult>(
                 new IndexKeysDefinitionBuilder<RankedResult>()
                    .Ascending(x => x.Name),
                 new CreateIndexOptions() { }),

                new CreateIndexModel<RankedResult>(
                 new IndexKeysDefinitionBuilder<RankedResult>()
                    .Ascending(x => x.Timestamp),
                 new CreateIndexOptions() { }),

                new CreateIndexModel<RankedResult>(
                 new IndexKeysDefinitionBuilder<RankedResult>()
                    .Ascending(x => x.CustomerID),
                 new CreateIndexOptions() { }),

                new CreateIndexModel<RankedResult>(
                 new IndexKeysDefinitionBuilder<RankedResult>()
                    .Ascending(x => x.NBAOfferID),
                 new CreateIndexOptions() { }),

                new CreateIndexModel<RankedResult>(
                 new IndexKeysDefinitionBuilder<RankedResult>()
                    .Ascending(x => x.Void),
                 new CreateIndexOptions() { }),
            };

            return res;
        }
    }

    public class OriginAccount
    {
        public string AccountID { get; set; }

        public string SubscriptionID { get; set; }

        public string SI { get; set; }
    }

    public class Package
    {
        public Account Account { get; set; }

        public string ProcessContext { get; set; }
    }

    public class Account
    {
        public string AccountID { get; set; }

        public string SI { get; set; }

        public string SubscriptionID { get; set; }
    }
}
