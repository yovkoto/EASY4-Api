namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public interface ISentNotificationEmailRepository : IReadWriteRepository<SentEmailNotificationEntity>
    {
    }
}
