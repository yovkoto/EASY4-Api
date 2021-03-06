namespace Light.Easy.Domain.Messaging.State
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Error;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class MessageBase
    {
        public string id { get; set; }

        public ERequestState state { get; set; }

        public object data { get; set; }

        public EasyException error { get; set; }
    }
}
