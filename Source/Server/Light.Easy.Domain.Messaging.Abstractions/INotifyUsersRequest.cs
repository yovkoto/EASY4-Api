namespace Light.Easy.Domain.Messaging.Abstractions
{
    using Light.Easy.Domain.Common.Enums;
    using System.Collections.Generic;

    public interface INotifyUsersRequest
    {
        public Dictionary<EEmailNotificationType, IEnumerable<string>> SentEmailNotifications { get; set; }
    }
}
