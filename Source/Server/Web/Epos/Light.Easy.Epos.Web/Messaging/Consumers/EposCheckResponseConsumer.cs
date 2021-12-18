//namespace Light.Easy.Epos.Web.Messaging.Consumers
//{
//    using Light.Easy.Epos.BusinessLogic.Abstractions;
//    using Light.Easy.Epos.Domain.Messaging;
//    using MassTransit;
//    using System.IO;
//    using System.Threading.Tasks;
//    using System.Xml.Linq;
//    using Domain.Xml.Extensions;
//    using System.Collections.Generic;
//    using Light.Easy.Domain.Abstractions;
//    using System;
//    using Light.Easy.Epos.Web.Messaging.Sagas;
//    using Microsoft.Extensions.Options;
//    using Light.Easy.Epos.Domain.Configuration;
//    using Microsoft.Extensions.Logging;

//    public class EposCheckResponseConsumer : IConsumer<IEposCheckMessage>
//    {
//        private readonly IEposClientService eposClientService;
//        private readonly ICache cache;
//        private readonly EposSettings options;
//        private readonly ILogger logger;

//        const string EposCheckResponseConsumerLockCacheKey = "epos:LastEposCheck";
//        const string EposCheckResponseRunningKey = "epos:CheckRunning";

//        static object _lock = new object();

//        public EposCheckResponseConsumer(IEposClientService eposClientService, ICache cache, IOptionsMonitor<EposSettings> options, ILogger<EposCheckResponseConsumer> logger)
//        {
//            this.eposClientService = eposClientService;
//            this.cache = cache;
//            this.options = options.CurrentValue;
//            this.logger = logger;
//        }

//        public async Task Consume(ConsumeContext<IEposCheckMessage> context)
//        {
//            DateTime? lastRun;
//            bool runNow = false;
//            lock (_lock)
//            {
//                if (this.cache.GetObjectAsync<bool>(EposCheckResponseRunningKey).Result)
//                {
//                    return;
//                }
//                lastRun = this.cache.GetObjectAsync<DateTime?>(EposCheckResponseConsumerLockCacheKey).Result;
//                DateTime now = DateTime.Now;
//                if (!lastRun.HasValue)
//                {
//                    runNow = true;
//                }
//                else if ((now - lastRun.Value).TotalSeconds > this.options.EposDelayCheckResponseSecs)
//                {
//                    runNow = true;
//                }

//                if (runNow)
//                {
//                    this.cache.SetObjectAsync(EposCheckResponseRunningKey, true).Wait();
//                    this.logger.LogDebug($"Make check to epos: {context.Message.CorrelationId}");
//                    this.cache.SetObjectAsync(EposCheckResponseConsumerLockCacheKey, now).Wait();
//                }
//            }

//            if (runNow)
//            {
                
//            }
//        }
//    }
//}
