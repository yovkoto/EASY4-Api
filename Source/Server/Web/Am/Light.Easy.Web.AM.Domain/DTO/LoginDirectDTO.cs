namespace Light.Easy.Web.Am.Domain.DTO
{
    using System;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;

    public class LoginDirectDTO : IContainsError
    {
        public string Token { get; set; }

        public EasyException Error { get; set; }

        public object Context { get; set; }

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
