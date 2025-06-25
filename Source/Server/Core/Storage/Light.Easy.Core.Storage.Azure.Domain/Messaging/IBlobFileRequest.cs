namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public interface IBlobFileRequest : IBlobIdentifier
    {
        bool RequiresLockedStorage { get; }

        bool IsArchive { get; }
    }
}
