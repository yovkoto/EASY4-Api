using Light.Easy.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.State
{
    public class MessageBase
    {
        public Guid id { get; set; }

        public ERequestState state { get; set; }

        public object data { get; set; }
    }
}
