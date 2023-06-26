namespace Light.Easy.Domain.Shared.Models.Filter
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;

    public class LinqFilterResponse : IContainsError
    {
        public int All { get; set; }
        public IList<ILinqFilterResponseModel> Data { get; set; }
        public Pagination Paging { get; set; }

        [JsonIgnore]
        public EasyException Error { get; set; }

        [JsonIgnore]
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
