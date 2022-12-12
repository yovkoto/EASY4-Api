namespace Light.Easy.Web.AM.Domain.Messages
{
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IAccountGetResponse
    {
        Guid CorrelationId { get; set; }

        public AccountDTO Account { get; set; }
    }
}
