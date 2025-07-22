namespace Light.Easy.Web.Otelo.Domain.Model.Legacy
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Newtonsoft.Json;
    using System;

    public class ImeiRegister : IContainsError
    {
        public string Msisdn { get; set; }

        public string Imei { get; set; }

        public string Message { get; set; }

        public string Result { get; set; }

        [JsonProperty("retailer_id")]
        public string Retailer_Id { get; set; }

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

    public class ImeiRegisterResult : IContainsError
    {
        public ImeiRegister Data { get; set; }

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
