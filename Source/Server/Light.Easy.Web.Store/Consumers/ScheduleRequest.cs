<<<<<<< HEAD:Source/Server/Light.Easy.Web.Store/Consumers/ScheduleRequest.cs
﻿namespace Light.Easy.Domain.Messaging.State
=======
﻿namespace Light.Easy.Web.Store.Consumers.Schedule
>>>>>>> 29cc605e94c4da19b1d2b90586f779450cea4f54:Source/Server/Light.Easy.Web.Store/Consumers/Schedule/ScheduleBrandRequest.cs
{
    using Automatonymous;
    using System;

    public class ScheduleRequest :
        SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public Guid RequestId { get; set; }

        public Guid RequestListenerId { get; set; }

        public int CurrentState { get; set; }
    }
}
