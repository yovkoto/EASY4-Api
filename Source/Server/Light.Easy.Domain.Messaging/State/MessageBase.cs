using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.State
{
    public class MessageBase
    {
        public Guid id { get; set; }

        public object Data { get; set; }
    }
}
