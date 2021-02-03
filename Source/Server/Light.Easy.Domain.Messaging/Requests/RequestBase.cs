using System;

namespace Light.Easy.Domain.Messaging.Requests
{
    public interface IRequestBase  
    {
        public Guid ListenerId { get; set; }
    }
}
