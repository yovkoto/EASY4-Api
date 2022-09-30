namespace Light.Easy.Web.Am.Domain.Models
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class AccountRmsResponse : IContainsError
    {
        public List<string> Voids { get; set; } = new List<string>();

        public EasyException Error { get; set; }

        public object Context { get; set; }

        public void AppendError(EasyException error) {
            this.Error = error;
        }
    }
}
