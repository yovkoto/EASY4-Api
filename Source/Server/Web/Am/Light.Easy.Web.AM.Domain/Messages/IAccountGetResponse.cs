namespace Light.Easy.Web.AM.Domain.Messages
{
    using System;
    using Light.Easy.Domain.Data.DTO;

    public interface IAccountGetResponse
    {
        Guid CorrelationId { get; set; }

        public AccountDTO Account { get; set; }
    }
}
