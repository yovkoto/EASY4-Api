namespace Light.Easy.Cron.BusinessLogic.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;

    public class EVAGetOteloSubscriptionsResponse : Base, IApiResponse<DataRaw>
    {
        public DataRaw Data { get; set; }

        public ApiError Error { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public bool Ok { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public NetResult Result { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public Dictionary<string, string> Headers { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public string GetHeaders()
        {
            if (this.Headers == null)
            {
                return null;
            }

            return string.Join(Defaults.DefaultListSeparator, this.Headers.Select(x => $"{x.Key}={x.Value}").ToList());
        }
    }

    public class DataRaw
    {
        public List<Data> data { get; set; }
    }

    public class Base
    {
        public string success { get; set; }

        public string message { get; set; }
    }

    public class Data
    {
        [JsonProperty(PropertyName = "void")]
        public string vodafoneId { get; set; }

        public string contact_forename { get; set; }

        public string contact_lastname { get; set; }

        public string contact_salutation { get; set; }

        public string cell { get; set; }

        public string mail { get; set; }

        public string plz { get; set; }

        public string otelo { get; set; }

        public string vodafone { get; set; }

        public string festnetz { get; set; }

        public string FullName
        {
            get
            {
                return string.Format(
                    "salutation: {0}; firstname: {1}; surname: {2}",
                    this.contact_salutation ?? "{null}",
                    this.contact_forename ?? "{null}",
                    this.contact_lastname ?? "{null}");
            }
        }

        public override string ToString()
        {
            return string.Format(
                "void: {0}; contact: {1}; cell: {2}; mail: {3}",
                this.vodafoneId ?? "{null}",
                this.FullName ?? "{null}",
                this.cell ?? "{null}",
                this.mail ?? "{null}");
        }
    }
}
