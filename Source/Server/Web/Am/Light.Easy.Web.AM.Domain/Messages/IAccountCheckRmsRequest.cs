namespace Light.Easy.Web.AM.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IAccountCheckRmsRequest
    {
        Guid CorrelationId { get; set; }

        string Void { get; set; }
    }
}
