namespace Light.Easy.Web.Am.Domain.Models
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;

    public class AccountRmsResponse : IContainsError
    {
        public List<string> Voids { get; set; } = new List<string>();

        public EasyException Error { get; set; }

        public object Context { get; set; }

        public void AppendError(EasyException error)
        {
            this.Error = error;
        }
    }
}
