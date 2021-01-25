using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.State
{
    public interface INotifyListener
    {
        Guid ListenerId { get; }
    }
}
