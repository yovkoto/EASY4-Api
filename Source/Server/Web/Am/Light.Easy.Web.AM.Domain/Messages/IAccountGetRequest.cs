namespace Light.Easy.Web.AM.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IAccountGetRequest
    {
        Guid CorrelationId { get; set; }

        string Void { get; set; }
    }
}
