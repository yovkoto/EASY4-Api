namespace Light.Easy.Web.AM.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IAccountCheckRmsResponse
    {
        Guid CorrelationId { get; set; }

        public string[] Voids { get; set; }
    }
}
