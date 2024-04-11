namespace Light.Easy.Domain.Common.Interfaces
{
    using System.Collections.Generic;

    public interface IHasProperties
    {
        Dictionary<string, object> GetProperties();
    }
}
