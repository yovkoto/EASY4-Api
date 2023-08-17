namespace Light.Easy.Domain.Common.Models
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;

    public class ContainsErrorResponse : ContainsErrorBase
    {
    }

    public abstract class ContainsErrorBase : IContainsError
    {
        [NotMapped]
        public EasyException Error { get; set; }

        [NotMapped]
        public object Context { get; set; }

        [NotMapped]
        public object Data { get; set; }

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

                // ((IContainsError)this).AppendError(error);
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }
    }
}
