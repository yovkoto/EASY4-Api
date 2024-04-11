namespace Bibeto.Sql.Bulk
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.ChangeTracking;
    using Microsoft.EntityFrameworkCore.Metadata;
    using Newtonsoft.Json;

    public static class Defaults
    {
        public const string DateTimeFormatIso = "yyyy-MM-ddTHH:mm:ss";
    }

    public class BulkManager
    {
        public DbTable<T> Run<T>(DbContext context)
        {
            var t = context.GetInfo<T>();

            var all = context.ChangeTracker.Entries();

            t.Apply(context, all);

            var commands = string.Join("\n\r", t.Scripts);

            var con = context.Database.GetDbConnection();
            var cmd = con.CreateCommand();
            cmd.CommandText = commands;
            if (con.State != System.Data.ConnectionState.Open)
            {
                con.Open();
            }

            cmd.CommandTimeout = 3000;
            cmd.ExecuteNonQuery();

            return t;
        }
    }

    public static class DbContextExtensions
    {
        public static DbTable<T> GetInfo<T>(this DbContext context)
        {
            var type = typeof(T);

            var entityType = context.Model.FindEntityType(type.FullName);

            // Table info
            var tableName = entityType.GetTableName();
            var tableSchema = entityType.GetSchema();

            DbTable<T> res = new DbTable<T>(type.Name, tableSchema);

            // Column info
            foreach (var property in entityType.GetProperties())
            {
                res.AddColumn(new DbColumn(property));
            }

            return res;
        }
    }

    public static class ReflectionExtensions
    {
        public static List<string> ToListOfPropertyNames<T>(this T source)
        {
            Type targetType = source.GetType();

            var res = new List<string>();

            IList<PropertyInfo> props = new List<PropertyInfo>(targetType.GetProperties());

            foreach (var p in props)
            {
                res.Add(p.Name);
            }

            return res;
        }

        public static T CloneJson<T>(this T obj)
        {
            string data = JsonConvert.SerializeObject(obj);

            return JsonConvert.DeserializeObject<T>(data);
        }

        public static Dictionary<string, string> ToDictionaryOfStrings<T>(this T source)
        {
            Type targetType = source.GetType();

            var res = new Dictionary<string, string>();

            IList<PropertyInfo> props = new List<PropertyInfo>(targetType.GetProperties());

            foreach (var p in props)
            {
                try
                {
                    var value = p.GetValue(source, null);

                    if (p.PropertyType == typeof(DateTime))
                    {
                        res.Add(p.Name, value == null ? null : ((DateTime)value).ToString(Defaults.DateTimeFormatIso));
                    }
                    else
                    {
                        res.Add(p.Name, value == null ? null : value.ToString());
                    }
                }
                catch
                {
                }
            }

            return res;
        }

        public static object GetPropertyValue(object obj, string propertyName)
        {
            foreach (var prop in propertyName.Split('.').Select(s => obj.GetType().GetProperty(s)))
            {
                obj = prop.GetValue(obj, null);
            }

            return obj;
        }
    }

    public class DbTable<T>
    {
        // public List<T> Modieifed { get; private set; }
        private List<string> updates = new List<string>();

        private List<string> inserts = new List<string>();

        public List<string> Scripts
        {
            get
            {
                var res = new List<string>();

                res.AddRange(this.inserts);
                res.AddRange(this.updates);

                return res;
            }
        }

        public List<string> Updates
        {
            get { return this.updates; }
        }

        public List<string> Inserts
        {
            get { return this.inserts; }
        }

        public List<DbColumn> Columns { get; private set; }

        public string Name { get; private set; }

        public string Schema { get; private set; }

        public string Allias { get; private set; }

        public DbTable(
            string name,
            string schema,
            string allias = null)
        {
            this.Name = name;

            this.Schema = schema;

            this.Allias = allias ?? this.Name;

            this.Columns = new List<DbColumn>();
        }

        public void AddColumn(DbColumn column)
        {
            this.Columns.Add(column);
        }

        public string ToSqlCreate(string allias = null)
        {
            return $"CREATE TABLE [${(string.IsNullOrEmpty(allias) ? this.Name : allias)}] (${string.Join(",", this.Columns.Select(x => x.ToString()))});";
        }

        private string GetSqlInsert(T data, string allias = null)
        {
            var props = data.ToListOfPropertyNames<T>();

            var key = this.Columns.Where(x => x.IsPrimaryKey).FirstOrDefault();

            if (key.ValueGenerated)
            {
                props.Remove(key.FieldName);
            }

            var cols = string.Join(", ", this.Columns.Where(x => props.Contains(x.FieldName)).Select(x => x.KeyForName).ToList());
            var vals = string.Join(", ", this.Columns.Where(x => props.Contains(x.FieldName)).Select(x => x.KeyForValue).ToList());
            var sql = $"INSERT INTO {this.Schema}.{(string.IsNullOrEmpty(allias) ? this.Name : allias)}({cols}) VALUES({vals});";

            this.ApplyValues(data, ref sql);

            return sql;
        }

        private string GetSqlUpdate(DbContext context, EntityEntry entry, string allias = null)
        {
            T obj = (T)entry.Entity;

            var sql = $"UPDATE {this.Schema}.{this.Name} SET ";
            List<string> toUpdate = new List<string>();

            var key = this.Columns.Where(x => x.IsPrimaryKey).First();

            foreach (var c in this.Columns)
            {
                if (c.FieldName == key.FieldName)
                {
                    continue;
                }

                object newVal = context.Entry(entry.Entity).Property(c.FieldName).CurrentValue;
                object oldVal = context.Entry(entry.Entity).Property(c.FieldName).OriginalValue;

                bool changed = false;

                if (newVal != null && oldVal != null && newVal.ToString() != oldVal.ToString())
                {
                    changed = true;
                }
                else if (newVal != null && oldVal == null)
                {
                    changed = true;
                }
                else if (newVal == null && oldVal != null)
                {
                    changed = true;
                }

                if (changed)
                {
                    toUpdate.Add($"{c.KeyForName} = {c.KeyForValue}");
                }
            }

            sql += string.Join(",", toUpdate);
            sql += " WHERE " + key.KeyForName + " = " + key.KeyForValue + ";";

            this.ApplyValues(obj, ref sql);

            return sql;
        }

        public void Apply(DbContext context, IEnumerable<EntityEntry> modified)
        {
            foreach (var m in modified)
            {
                if (m.Entity.GetType() != typeof(T))
                {
                    continue;
                }

                if (m.State == EntityState.Added)
                {
                    this.inserts.Add(this.GetSqlInsert((T)m.Entity));
                }
                else
                {
                    this.updates.Add(this.GetSqlUpdate(context, m));
                }
            }
        }

        private void ApplyValues(T data, ref string sql)
        {
            var values = data.ToDictionaryOfStrings<T>();

            foreach (var v in values)
            {
                var c = this.Columns.Where(x => x.FieldName == v.Key).FirstOrDefault();

                // it is possible that we have an property in the entity which is not present in the db
                if (c == null)
                {
                    continue;
                }

                sql = sql.Replace(c.KeyForValue, v.Value == null ? "NULL" : $"'{v.Value}'");
            }
        }
    }

    public class DbColumn
    {
        private IProperty property;

        public DbColumn(IProperty property)
        {
            this.property = property;
        }

        public string FieldName
        {
            get { return this.property.Name; }
        }

        public Type FieldType
        {
            get { return this.property.ClrType; }
        }

        public string Name
        {
            get { return this.property.GetColumnName(); }
        }

        public bool IsPrimaryKey
        {
            get { return this.property.IsPrimaryKey(); }
        }

        public bool ValueGenerated
        {
            get { return this.property.ValueGenerated == Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAdd; }
        }

        public string KeyForValue
        {
            get { return "{" + this.FieldName + "}"; }
        }

        public string KeyForName
        {
            get { return "[" + this.Name + "]"; }
        }

        public override string ToString()
        {
            return $"[${this.property.GetColumnName()}] ${this.property.GetColumnType()} ${(this.property.IsNullable ? "NULL" : string.Empty)}";
        }
    }
}
