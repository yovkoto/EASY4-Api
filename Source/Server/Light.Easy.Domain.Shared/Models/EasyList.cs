namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Models;
    using System.Collections;
    using System.Collections.Generic;

    public interface IEasyList
    {
        IEnumerable Data { get; }
    }

    public class EasyList<T> : ContainsErrorBase, IEasyList
    {
        public IEnumerable<T> Data { get; set; }

        IEnumerable IEasyList.Data => this.Data;
    }
}
