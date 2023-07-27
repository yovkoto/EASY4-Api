namespace Light.Easy.Web.AM.Domain.Messages
{
    using System;

    public interface IAccountCheckRmsRequest
    {
        Guid CorrelationId { get; set; }

        string Void { get; set; }
    }
}
