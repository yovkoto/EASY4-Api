namespace Light.Easy.Gateway.Api.sys.defcon.Models
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class DefCon : IContainsError
    {
        public bool BookingAllowed { get; set; }
        public string Notification { get; set; }
        public int State { get; set; }
        public List<string> VoidAllowed { get; set; }
        public bool ContinueActivationWithoutContractsummary { get; set; }
        public List<DefConBrand> Brands { get; set; }

        [NotMapped]
        public EasyException Error { get; protected set; }

        [NotMapped]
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
                //((IContainsError)this).AppendError(error);
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }
    }
}
