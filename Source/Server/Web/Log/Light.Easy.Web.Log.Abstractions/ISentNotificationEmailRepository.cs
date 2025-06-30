namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Log.Domain;

    public interface ISentNotificationEmailRepository : IReadWriteRepository<SentEmailNotificationEntity>
    {
    }
}
