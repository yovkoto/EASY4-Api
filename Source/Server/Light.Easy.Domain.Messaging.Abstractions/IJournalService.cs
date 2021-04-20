using Light.Easy.Domain.Security;
using Light.Easy.Domain.Shared.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.Abstractions
{
    public interface IJournalService
    {
        void Publish(EasyPrincipal principal, JournalBusRequest journal);
    }
}
