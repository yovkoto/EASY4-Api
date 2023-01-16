namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public interface IEasyList
    {
        IEnumerable Data { get; }
    }

    public class EasyList<T> : IEasyList, IContainsError
    {
        [NotMapped]
        public EasyException Error { get; protected set; }

        [NotMapped]
        public object Context { get; set; }

        public IEnumerable<T> Data { get; set; }

        IEnumerable IEasyList.Data => this.Data;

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
                //((IContainsError)this).AppendError(error);
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }
    }
}
