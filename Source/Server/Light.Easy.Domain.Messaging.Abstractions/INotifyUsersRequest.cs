namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Enums;

    public interface INotifyUsersRequest
    {
        public Dictionary<EEmailNotificationType, IEnumerable<string>> SentEmailNotifications { get; set; }
    }
}
