namespace Light.Easy.Domain.Messaging.Abstractions
{
    using Light.Easy.Domain.Shared.Models;
    using System;

    public interface IAddDocumentToOrder
    {
        public Guid orderId { get; set; }

        public Document document { get; set; }
    }
}
