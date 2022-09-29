namespace Light.Easy.Domain.Shared.Messaging
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    public class JournalBusRequest
    {
        public JournalBusRequest()
        {
            this.Created = DateTime.Now;
        }

        public Guid OperationId { get; set; }

        public string Code { get; set; }

        public string Container { get; set; }

        public string Username { get; set; }

        public string Text { get; set; }

        public ERequestState Status { get; set; }

        public EJournalType Type { get; set; }

        public DateTime Created { get; set; }
    }
}
