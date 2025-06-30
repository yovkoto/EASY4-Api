namespace Light.Easy.Web.AM.Domain.Messages
{
    using Light.Easy.Domain.Data.DTO;
    using System;

    public interface IAccountGetResponse
    {
        Guid CorrelationId { get; set; }

        public AccountDTO Account { get; set; }
    }
}
