using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging
{
    public class MessageBase
    {
        public Guid operationId { get; set; }

        public MessageBase() {
            this.operationId = Guid.NewGuid();
        }
    }
}
