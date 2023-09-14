namespace Light.Easy.Domain.Shared.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Reflection;
    using Dapper;
    using Microsoft.Data.SqlClient;

    public class Mapper : IDisposable
    {
        private static readonly Assembly[] Assemblies;
        private readonly IDbConnection dbConnection;

        static Mapper() => Assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(x => x.FullName.Contains("Light.Easy"))
            .ToArray();

        public Mapper(string dbConnection) => this.dbConnection = new SqlConnection(dbConnection);

        public static bool TryGetTableName(string query, out string tableName, out string tableFullName)
        {
            tableName = null;
            tableFullName = null;

            Span<char> lower = stackalloc char[query.Length];
            ReadOnlySpan<char> spanQuery = query.AsSpan();
            spanQuery.ToLowerInvariant(lower);

            int fromIndex = lower.IndexOf("from");
            int dotIndex = spanQuery[(fromIndex + 1)..].IndexOf('.') + fromIndex + 1;
            int schemaFirstLetterIndex = fromIndex + 5;

            if (fromIndex == -1 || dotIndex == -1)
            {
                return false;
            }

            int spaceIndexAfterTableName = lower[dotIndex..].IndexOf(' ');
            int spaceIndex = spaceIndexAfterTableName + dotIndex;

            ReadOnlySpan<char> spanTableFullName = spaceIndexAfterTableName == -1
                ? spanQuery[schemaFirstLetterIndex..]
                : spanQuery[schemaFirstLetterIndex..spaceIndex];

            Span<char> newSpan = stackalloc char[spanTableFullName.Length];

            int newI = 0;
            for (int i = 0; i < spanTableFullName.Length; i++)
            {
                if (spanTableFullName[i] != '[' && spanTableFullName[i] != ']')
                {
                    newSpan[newI++] = spanTableFullName[i];
                }
            }

            Span<char> sanitizedSpan = newSpan[..newI];
            tableFullName = new string(sanitizedSpan);
            tableName = new string(sanitizedSpan[(sanitizedSpan.IndexOf('.') + 1)..]);

            return true;
        }

        public void Dispose() => this.dbConnection.Dispose();

        public IDBMap Map(params string[] queries)
        {
            if (this.dbConnection.State != ConnectionState.Open)
            {
                this.dbConnection.Open();
            }

            Dictionary<Type, List<object>> classes = new Dictionary<Type, List<object>>();
            Dictionary<string, List<IReadOnlyDictionary<string, object>>> dynamics = new Dictionary<string, List<IReadOnlyDictionary<string, object>>>();

            for (int i = 0; i < queries.Length; i++)
            {
                if (!TryGetTableName(queries[i], out string tableName, out string tableFullName))
                {
                    throw new ArgumentException("There is no table with the corresponding name or you didn't provide a table name");
                }

                Type targetType = Assemblies
                    .Select(assembly => assembly.GetTypes()
                        .FirstOrDefault(type => type.Name == tableName))
                    .FirstOrDefault(type => type != null);

                if (targetType != null)
                {
                    if (!classes.ContainsKey(targetType))
                    {
                        classes.Add(targetType, new List<object>());
                    }

                    classes[targetType].AddRange(this.dbConnection.Query(targetType, queries[i]));
                }
                else
                {
                    if (!dynamics.ContainsKey(tableFullName))
                    {
                        dynamics.Add(tableFullName, new List<IReadOnlyDictionary<string, object>>());
                    }

                    dynamics[tableFullName].AddRange(this.dbConnection.Query(queries[i]).Cast<IReadOnlyDictionary<string, object>>());
                }
            }

            return new DBMap(classes, dynamics);
        }

        private class DBMap : IDBMap
        {
            private readonly Dictionary<Type, List<object>> classes;

            private readonly Dictionary<string, List<IReadOnlyDictionary<string, object>>> dynamics;

            public DBMap(Dictionary<Type, List<object>> classes, Dictionary<string, List<IReadOnlyDictionary<string, object>>> dynamics)
            {
                this.classes = classes;
                this.dynamics = dynamics;
            }

            public IEnumerable<T> Get<T>() => this.classes[typeof(T)].Cast<T>();

            public IEnumerable<IReadOnlyDictionary<string, object>> Get(string tableName)
            {
                try
                {
                    return this.dynamics[tableName];
                }
                catch (KeyNotFoundException ex)
                {
                    throw new InvalidOperationException(@$"Either a class ""{tableName}"" doesn't exist or the table doesn't exist", ex);
                }
            }
        }
    }
}
