namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using Sentry.Extensibility;

    public class ExceptionTypeFilter<TException> : IExceptionFilter
        where TException : Exception
    {
        private readonly Type filteredType = typeof(TException);

        public bool Filter(Exception ex) => ex.GetType().IsInstanceOfType(this.filteredType) || ex.GetType() == this.filteredType;
    }
}
