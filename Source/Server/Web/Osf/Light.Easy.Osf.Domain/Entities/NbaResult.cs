namespace Light.Easy.Osf.Domain.Entities
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MongoDB.Driver;

    public class NbaResultMG : EntityMG<NbaResultMG, NbaResult>, IMongoBase, IHasId, IMongoIndexedCollection<NbaResult>
    {
        public IEnumerable<CreateIndexModel<NbaResult>> GetIndexes()
        {
            throw new System.NotImplementedException();
        }
    }

    public class NbaResult : IHasId, IHasCreator
    {
        public string OrderId { get; set; }

        public string Outcome { get; set; }

        public List<RankedResult> RankedResults { get; set; }

        public string Creator { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

        public object GetId()
        {
            throw new System.NotImplementedException();
        }
    }

    public class RankedResult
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
    }

    public class OriginAccount
    {
        public string AccountId { get; set; }

        public string SubscriptionId { get; set; }

        public string SI { get; set; }
    }
}
