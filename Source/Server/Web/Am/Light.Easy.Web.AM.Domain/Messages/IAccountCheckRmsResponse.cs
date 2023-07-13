namespace Light.Easy.Web.AM.Domain.Messages
{
    using System;

    public interface IAccountCheckRmsResponse
    {
        Guid CorrelationId { get; set; }

        public string[] Voids { get; set; }
    }
}
