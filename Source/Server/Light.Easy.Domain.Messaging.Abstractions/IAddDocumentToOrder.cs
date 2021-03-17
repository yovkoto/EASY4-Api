using Light.Easy.Domain.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.Abstractions
{
    public interface IAddDocumentToOrder
    {
        public Guid orderId { get; set; }

        public Document document { get; set; }
    }
}
