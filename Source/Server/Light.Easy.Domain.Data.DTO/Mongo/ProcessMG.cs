namespace Light.Easy.Domain.Data.DTO.Mongo
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;

    /// <summary>
    /// This is kind a wrapper for easy access to process data in mongo.
    /// </summary>
    public class ProcessMG : EntityMG<ProcessMG, ProcessDTO>, IMongoBase { }
}