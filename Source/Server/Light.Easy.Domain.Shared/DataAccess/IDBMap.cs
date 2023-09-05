namespace Light.Easy.Domain.Shared.DataAccess
{
    using System.Collections.Generic;

    public interface IDBMap
    {
        IEnumerable<T> Get<T>();

        IEnumerable<IReadOnlyDictionary<string, object>> Get(string tableName);
    }
}
