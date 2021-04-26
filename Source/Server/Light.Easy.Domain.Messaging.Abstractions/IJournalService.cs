namespace Light.Easy.Domain.Messaging.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Messaging;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IJournalService
    {
        void Publish(EasyPrincipal principal, JournalBusRequest journal);
    }
}
