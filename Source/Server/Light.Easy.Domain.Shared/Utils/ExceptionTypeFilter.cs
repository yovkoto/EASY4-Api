namespace Light.Easy.Domain.Shared.Utils
{
    using Sentry.Extensibility;
    using System;

    public class ExceptionTypeFilter<TException> : IExceptionFilter
        where TException : Exception
    {
        private readonly Type filteredType = typeof(TException);

        public bool Filter(Exception ex) => ex.GetType() == this.filteredType;
    }
}
