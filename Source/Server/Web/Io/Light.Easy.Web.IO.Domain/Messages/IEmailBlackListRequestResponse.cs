namespace Light.Easy.Web.IO.Domain.Messages
{
    using Light.Easy.Web.IO.Domain.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IEmailBlackListRequestResponse
    {
        EmailBlackList EmailBlackList { get; }
    }
}
