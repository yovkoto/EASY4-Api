namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Shared.Interfaces;
    using System;
    using Light.Easy.Domain.Common.Log;
    using Light.Easy.Domain.Shared.Interfaces;

    public class LogWebRequest : ILimitedSizedObject<LogWebRequest>
    {
        /// <summary>
        /// Just a dummy field to compile. DB entity WebRequest will be removed.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// This is the linking id to Elastic logs.
        /// </summary>
        public Guid? KId { get; set; }

        public DateTime Changed { get; set; } = DateTime.Now;

        public DateTime Started { get; set; } = DateTime.Now;

        public DateTime? Ended { get; set; }

        public Guid OperationId { get; set; }

        public Guid? ParentId { get; set; }

        public string Container { get; set; }

        public string Username { get; set; }

        public string Request { get; set; }

        public string Response { get; set; }

        public string RequestHeaders { get; set; }

        public string ResponseHeaders { get; set; }

        public int HttpCode { get; set; }

        public string Method { get; set; }

        public string DetailCode { get; set; }

        public string Url { get; set; }

        public LogContextBase LogContext { get; set; }

        public int GetSize()
        {
            int size = 0;

            size += 2 * 8; // we have x2 DateTime's each 8 bytes

            if (this.Ended.HasValue)
            {
                size += 8;
            }

            size += 4; // we have one int with size 4 bytes

            size += 16; // we have one Guid with 16 bytes size

            if (this.ParentId.HasValue)
            {
                size += 16;
            }

            if (!string.IsNullOrEmpty(this.Container))
            {
                size += this.Container.Length * 2; // cause one char is 2 bytes
            }

            if (!string.IsNullOrEmpty(this.Username))
            {
                size += this.Username.Length * 2; // cause one char is 2 bytes
            }

            if (!string.IsNullOrEmpty(this.Request))
            {
                size += this.Request.Length * 2; // cause one char is 2 bytes
            }

            if (!string.IsNullOrEmpty(this.Response))
            {
                size += this.Response.Length * 2; // cause one char is 2 bytes
            }

            if (!string.IsNullOrEmpty(this.RequestHeaders))
            {
                size += this.RequestHeaders.Length * 2; // cause one char is 2 bytes
            }

            if (!string.IsNullOrEmpty(this.ResponseHeaders))
            {
                size += this.ResponseHeaders.Length * 2; // cause one char is 2 bytes
            }

            if (!string.IsNullOrEmpty(this.Method))
            {
                size += this.Method.Length * 2; // cause one char is 2 bytes
            }

            if (!string.IsNullOrEmpty(this.DetailCode))
            {
                size += this.DetailCode.Length * 2; // cause one char is 2 bytes
            }

            if (!string.IsNullOrEmpty(this.Url))
            {
                size += this.Url.Length * 2; // cause one char is 2 bytes
            }

            return size;
        }

        public LogWebRequest MeasureAndTruncateObject(int maxSizeInBytes = 262144)
        {
            if (this.GetSize() > maxSizeInBytes)
            {
                return new LogWebRequest()
                {
                    Changed = this.Changed,
                    Started = this.Started,
                    Ended = this.Ended,
                    OperationId = this.OperationId,
                    ParentId = this.ParentId,
                    Container = this.Container,
                    Username = this.Username,
                    Request = this.Request,
                    KId = this.KId,
                    // the Truncation of object size happens here
                    Response = null,

                    RequestHeaders = this.RequestHeaders,
                    ResponseHeaders = this.ResponseHeaders,
                    HttpCode = this.HttpCode,
                    Method = this.Method,
                    DetailCode = this.DetailCode,
                    Url = this.Url
                };
            }

            return this;
        }
    }
}
