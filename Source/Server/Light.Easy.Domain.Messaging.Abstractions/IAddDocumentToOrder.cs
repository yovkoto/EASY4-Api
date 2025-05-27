namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System;
    using Light.Easy.Domain.Shared.Models;

    public interface IAddDocumentToOrder
    {
        Guid orderId { get; set; }

        string username { get; set; }

        Document document { get; set; }

        string IdNowRemoteOrderId { get; set; }
    }

    public class AddDocumentToOrder : IAddDocumentToOrder
    {
        public Guid orderId { get; set; }

        public string username { get; set; }

        public Document document { get; set; }

        public string IdNowRemoteOrderId { get; set; }
    }
}
