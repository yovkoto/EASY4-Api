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
        public EasyList()
        {

        }

        public EasyList(IEnumerable<T> data)
        {
            this.Data = data;
        }

        public IEnumerable<T> Data { get; set; }

        IEnumerable IEasyList.Data => this.Data;
    }
}
