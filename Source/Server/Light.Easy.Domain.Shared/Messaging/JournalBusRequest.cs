namespace Light.Easy.Domain.Shared.Messaging
{
    using Light.Easy.Domain.Common.Enums;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class JournalBusRequest
    {
        public Guid operationId { get; set; }

        public string container { get; set; }

        public string username { get; set; }

        public string text { get; set; }

        public ERequestState status { get; set; }

        public EJournalType type { get; set; }
    }
}
