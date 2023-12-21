namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    public static class FilterHelper
    {
        public static IEnumerable<T> ApplyFilter<T, S>(
            this IQueryable<T> list,
            FilterConfig config)
        {
            ParameterExpression par = Expression.Parameter(typeof(T));

            MemberExpression prop = Expression.Property(par, config.DataField);

            Expression expression = null;

            foreach (object value in config.GetValues<S>())
            {
                Expression expression2 = Expression.Equal(prop, Expression.Constant(value));

                if (expression == null)
                {
                    expression = expression2;
                }
                else
                {
                    // Expression<Func<CommentUrlCommon, bool>> predicate = f => f.Id == 1;
                    if (config.Expression == EFilterExpression.oneof)
                    {
                        var hasFlagMethod = typeof(S).GetMethod(nameof(Enum.HasFlag));

                        expression2 = Expression.Call(prop, hasFlagMethod, Expression.Convert(Expression.Constant(value), typeof(Enum)));

                        expression = Expression.OrElse(expression, expression2);
                    }
                    else if (config.Expression == EFilterExpression.all)
                        expression = Expression.AndAlso(expression, expression2);
                }
            }

            var query = list.AsQueryable();

            if (expression != null)
            {
                var lambda = Expression.Lambda<Func<T, bool>>(expression, par);

                query = query.Where(lambda);
            }

            return query;
        }
    }

    public enum EDemoDealerType
    {
        undefined = 0,
        Fachhanedler = 1,
        Online = 2,
        Ultimate = 4
    }

    public class FilterTarget
    {
        public EDemoDealerType RetailChannelId { get; set; }

        public string Name { get; set; }
    }

    public class FilterConfig
    {
        public string DataField { get; set; }

        public string SourceField { get; set; }

        public object TargetValue { get; set; }

        public EFilterExpression Expression { get; set; }

        public string GetQuery()
        {
            if (this.TargetValue == null)
                throw new NullReferenceException();

            switch (this.Expression)
            {
                case EFilterExpression.oneof:
                    return this.GetQueryOneOf();
                case EFilterExpression.equals:
                default:
                    return this.GetQuery();
            }

            throw new InvalidOperationException();
        }

        private string GetQuerySimple()
        {
            return $" x => x.{this.DataField} == \"{this.TargetValue.ToString()}\"";
        }

        private string GetQueryOneOf()
        {
            string s = string.Join(" or ",
                ((IList<string>)this.TargetValue).Select(y => $" x => x.{this.DataField} == \"{y}\")").ToList());

            return $" x => x.{this.DataField} == \"{this.TargetValue.ToString()}\"";
        }

        public IEnumerable<T> GetValues<T>()
        {
            return (List<T>)this.TargetValue;
        }

        public IEnumerable<string> Values
        {
            get
            {
                if (this.TargetValue == null)
                    throw new ArgumentNullException();

                if (this.Expression == EFilterExpression.equals)
                    yield return this.TargetValue.ToString();
                else
                    foreach (var s in ((IList<string>)this.TargetValue))
                        yield return s;
            }
        }
    }

    public enum EFilterExpression
    {
        equals = 1,
        oneof = 2,
        all = 4
    }
}
