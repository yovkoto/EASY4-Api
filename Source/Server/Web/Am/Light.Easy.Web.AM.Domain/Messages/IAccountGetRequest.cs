namespace Light.Easy.Web.AM.Domain.Messages
{
    using System;

    public interface IAccountGetRequest
    {
        Guid CorrelationId { get; set; }

        string Void { get; set; }
    }
}
