namespace MassTransit.Definition
{
    using System;
    using System.Text;
    using MassTransit.Metadata;
    using MassTransit.Util;

    /// <summary>
    /// The default endpoint name formatter, which simply trims the words Consumer, Activity, and Saga
    /// from the type name. If you need something more readable, consider the <see cref="SnakeCaseEndpointNameFormatter" />
    /// or the <see cref="KebabCaseEndpointNameFormatter" />.
    /// </summary>
    public class LightCaseEndpointNameFormatter :
        IEndpointNameFormatter
    {
        private static readonly char[] RemoveChars = { '.', '+' };

        private readonly bool includeNamespace;
        private readonly string prefix;

        /// <summary>
        /// Initializes a new instance of the <see cref="LightCaseEndpointNameFormatter"/> class.
        /// Default endpoint formatter, which does not have a separator between words.
        /// </summary>
        /// <param name="includeNamespace">If true, the namespace is included in the name</param>
        public LightCaseEndpointNameFormatter(bool includeNamespace)
        {
            this.includeNamespace = includeNamespace;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LightCaseEndpointNameFormatter"/> class.
        /// Default endpoint formatter, which does not have a separator between words.
        /// </summary>
        /// <param name="prefix">Prefix to start the name, should match the casing of the formatter (such as Dev or PreProd)</param>
        /// <param name="includeNamespace">If true, the namespace is included in the name</param>
        public LightCaseEndpointNameFormatter(string prefix, bool includeNamespace)
        {
            this.prefix = prefix;
            this.includeNamespace = includeNamespace;
        }

        protected LightCaseEndpointNameFormatter()
        {
            this.includeNamespace = false;
        }

        public string Separator => ".";

        public string TemporaryEndpoint(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
            {
                tag = "endpoint";
            }

            var host = HostMetadataCache.Host;

            var sb = new StringBuilder(host.MachineName.Length + host.ProcessName.Length + tag.Length + 35);

            foreach (var c in host.MachineName)
            {
                if (char.IsLetterOrDigit(c) || c == '_')
                {
                    sb.Append(c);
                }
            }

            sb.Append('_');
            foreach (var c in host.ProcessName)
            {
                if (char.IsLetterOrDigit(c) || c == '_')
                {
                    sb.Append(c);
                }
            }

            sb.Append('_');
            sb.Append(tag);
            sb.Append('_');
            sb.Append(NewId.Next().ToString(FormatUtil.Formatter));

            return sb.ToString();
        }

        public string Consumer<T>()
            where T : class, IConsumer
        {
            return this.GetConsumerName<T>();
        }

        public string Message<T>()
            where T : class
        {
            return this.GetMessageName(typeof(T));
        }

        public string Saga<T>()
            where T : class, ISaga
        {
            return this.GetSagaName<T>();
        }

        public string ExecuteActivity<T, TArguments>()
            where T : class, IExecuteActivity<TArguments>
            where TArguments : class
        {
            var activityName = this.GetActivityName<T>();

            return $"{activityName}_execute";
        }

        public string CompensateActivity<T, TLog>()
            where T : class, ICompensateActivity<TLog>
            where TLog : class
        {
            var activityName = this.GetActivityName<T>();

            return $"{activityName}_compensate";
        }

        public virtual string SanitizeName(string name)
        {
            return name.ToLower();
        }

        private string GetConsumerName<T>()
        {
            if (typeof(T).IsGenericType)
            {
                return this.SanitizeName(this.FormatName(typeof(T).GetGenericArguments()[0]));
            }

            var consumerName = this.FormatName(typeof(T));

            // if (consumerName.EndsWith(consumer, StringComparison.InvariantCultureIgnoreCase))
            //    consumerName = consumerName.Substring(0, consumerName.Length - consumer.Length);
            return this.SanitizeName(consumerName);
        }

        private string GetMessageName(Type type)
        {
            if (type.IsGenericType)
            {
                return this.SanitizeName(this.FormatName(type.GetGenericArguments()[0]));
            }

            var messageName = type.Name;

            return this.SanitizeName(messageName);
        }

        private string GetSagaName<T>()
        {
            const string saga = "Saga";

            var sagaName = this.FormatName(typeof(T));

            if (sagaName.EndsWith(saga, StringComparison.InvariantCultureIgnoreCase))
            {
                sagaName = sagaName.Substring(0, sagaName.Length - saga.Length);
            }

            return this.SanitizeName(sagaName);
        }

        private string GetActivityName<T>()
        {
            const string activity = "Activity";

            var activityName = this.FormatName(typeof(T));

            if (activityName.EndsWith(activity, StringComparison.InvariantCultureIgnoreCase))
            {
                activityName = activityName.Substring(0, activityName.Length - activity.Length);
            }

            return this.SanitizeName(activityName);
        }

        private string FormatName(Type type)
        {
            var name = this.includeNamespace
                ? string.Join(".", TypeMetadataCache.GetShortName(type).Split(RemoveChars))
                : type.Name;

            return string.IsNullOrWhiteSpace(this.prefix) ? name : this.prefix + name;
        }
    }
}