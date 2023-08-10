namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using Newtonsoft.Json;
    using System;

    [Serializable]
    public class AnswerInfo
    {
        [JsonIgnore]
        public EActivationRequestStatus status { get; set; }

        public string ResponseId { get; set; }

        public string Id { get; set; }

        public string ContractId { get; set; }

        public string CustomerId { get; set; }

        public string CustomerPassword { get; set; }

        public string ErrorCode { get; set; }

        public string StatusCode { get; set; }

        public string MobileNumber { get; set; }

        public string Sim { get; set; }

        public string Imei { get; set; }

        public string Info { get; set; }

        public DateTime TimeStamp { get; set; }

        public bool IsFinal { get; set; }

        public string Binary { get; set; }

        /// <summary>
        /// if otelo then the MandatntenRefenrenzNummer
        /// if kabel the district of checkaddress
        /// </summary>
        public string Mref { get; set; }

        public string Token { get; set; }

        public string Text { get; set; }

        public string Customer { get; set; }

        public string Product { get; set; }

        public AnswerError answerError { get; set; }

        public string GetErrorInfo()
        {
            if (!string.IsNullOrEmpty(this.ErrorCode))
                return string.Format("({0}) {1}", this.ErrorCode, this.Info);

            return this.Info;
        }

        public MiddlewareError ToMiddlewareError()
        {
            return new MiddlewareError()
            {
                status = this.answerError.code.IsNumeric() ? int.Parse(this.answerError.code) : 500,
                title = "error",
                detail = new MiddlewareErrorDetail()
                {
                    code = this.answerError.code.IsNumeric() ? int.Parse(this.answerError.code) : 500,
                    text = this.answerError.message
                }
            };
        }

        public static AnswerInfo TryParse(string data)
        {
            AnswerInfo res = new AnswerInfo();

            try
            {
                res = JsonConvert.DeserializeObject<AnswerInfo>(data);
            }
            catch (Exception)
            {
            }

            return res;
        }
    }

    [Serializable]
    public class AnswerError
    {
        public string code { get; set; }

        public string message { get; set; }

        public string suggestion { get; set; }

        public bool blockFeedback { get; set; }
    }
}
