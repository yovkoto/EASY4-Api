using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.Responses
{
    public class ResponseBase : MessageBase
    {
        public object data { get; set; }

        public ResponseBase() : base() { }
    }
}
