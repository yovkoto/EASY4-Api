namespace Light.Easy.Cable.Web.Messaging
{
    using MassTransit;
    using System;
    using System.Collections.Generic;

    public interface ISendOrderDocumentsResponse
    {
        Guid CorrelationId { get; set; }

        MessageData<byte[]> Pdf { get; set; }

        string FileName { get; set; }
    }
}
