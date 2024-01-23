namespace Light.Easy.Domain.Abstractions
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using MongoDB.Bson.Serialization.Attributes;
    using Newtonsoft.Json;

    public interface ICollectable<T>
    {
        Dictionary<string, T> Collection { get; set; }

        void Collect(T item);
    }

    public class CollectableResponse<T> : Collectable<T>
        where T : IHasId, IHasRequestStatus
    {
        public bool IsDone
        {
            get
            {
                if (this.Collection != null)
                {
                    return this.Collection.Count == this.Collection
                        .Where(x => x.Value.Status == ERequestStatus.Failed || x.Value.Status == ERequestStatus.Done)
                        .Count();
                }

                return false;
            }
        }
    }

    public class Collectable<T> : ICollectable<T>
        where T : IHasId
    {
        public Dictionary<string, T> Collection { get; set; }

        /// <summary>
        /// Will add or update an item within/to the collection.
        /// </summary>
        /// <param name="item">Object to be added <see cref="T"/>.</param>
        public virtual void Collect(T item)
        {
            if (this.Collection == null)
            {
                this.Collection = new Dictionary<string, T>();
            }

            var key = item.GetId().ToString();

            if (this.Collection.ContainsKey(key))
            {
                this.Collection[key] = item;
            }
            else
            {
                this.Collection.Add(key, item);
            }
        }
    }
}
