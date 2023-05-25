namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IBlobSearchRequest : IBlobIdentifier { }

    public interface IBlobListRequest : IBlobContainer { }
}
