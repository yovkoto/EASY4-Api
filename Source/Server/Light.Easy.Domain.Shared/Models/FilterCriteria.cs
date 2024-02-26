namespace Light.Easy.Domain.Shared.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Error;

    public class FilterCriteria
    {
        public string Needle { get; set; }
    }

    public class FilterCriteriaPagination : FilterCriteria
    {
        public Pagination Paging { get; set; }

        public IEnumerable<Sort> Sort { get; set; }

        public string GetSort()
        {
            if (this.Sort != null && this.Sort.Count() > 0)
            {
                return string.Join(Defaults.DefaultSqlSeparator, this.Sort.Select(x => x.ToString()).ToArray());
            }

            return null;
        }
    }

    public class QueryCriteriaPagination : FilterCriteriaPagination
    {
        public IEnumerable<Query> Query { get; set; }

        public string GetQuery()
        {
            if (this.Query != null && this.Query.Count() > 0)
            {
                return string.Join(Defaults.DefaultSqlSeparator, this.Query.Select(x => x.ToString()).ToArray());
            }

            return null;
        }
    }

    public class Query
    {
        public string Field { get; set; }

        public object Value { get; set; }

        public EQueryOperator Operator { get; set; }

        public override string ToString()
        {
            if (this.Operator == EQueryOperator.equal)
            {
                return $"{this.Field} = {this.Value}";
            }
            else if (this.Operator == EQueryOperator.greaterThen)
            {
                return $"{this.Field} > {this.Value}";
            }
            else if (this.Operator == EQueryOperator.lowerThen)
            {
                return $"{this.Field} < {this.Value}";
            }

            return null;
        }
    }

    public class Pagination
    {
        public int Start { get; set; }

        public int PageSize { get; set; }

        public int All { get; set; }
    }

    public class Sort
    {
        public string Column { get; set; }

        public ESortDirection Direction { get; set; }

        public override string ToString()
        {
            return $"{this.Column} {this.Direction.ToString()}";
        }
    }

    public class FilterResponse : IContainsError
    {
        public Pagination Paging { get; set; }

        public EasyException Error { get; set; }

        public ApiError ApiError { get; set; }

        public string Compatibility { get; set; }

        public object Context { get; set; }

        /// <summary>
        /// Will add an Error object to current object, if supported
        /// </summary>
        /// <param name="error">The <see cref="EasyException"/> to be added </param>
        /// <exception cref="System.ArgumentException">Thrown whrn object does not implement IContainsError</exception>
        public void AppendError(EasyException error)
        {
            if (this is IContainsError)
            {
                this.Error = error;
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }
    }
}
