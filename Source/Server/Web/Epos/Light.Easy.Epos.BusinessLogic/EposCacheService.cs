namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using static Light.Easy.Domain.Common.Constants;

    public class EposCacheService : IEposCacheService
    {
        private readonly ICache cache;

        private EposCacheItem item;

        public EposCacheService(ICache cache)
        {
            this.cache = cache;
        }

        public async Task<T> Load<T>(string taskId)
        {
            this.item = new EposCacheItem()
            {
                TaskId = taskId
            };

            await this.Refresh();

            return this.Unwrap<T>();
        }

        public async Task Save()
        {
            if (this.item == null)
            {
                throw new EasyException(ErrorCodes.Container.Epos.EposCacheItemNotLoaded);
            }

            await this.cache.SetObjectAsync(this.item);
        }

        public async Task Save<T>(T item)
            where T : ICacheable
        {
            if (item == null)
            {
                throw new EasyException(ErrorCodes.Container.Epos.EposCacheItemNotLoaded);
            }

            var ci = item as EposCacheItem;
            if (ci.Request == null)
            {
                System.Diagnostics.Trace.WriteLine("Save EposCache wrong");
            }

            System.Diagnostics.Trace.WriteLine("Save EposCache: " + item.Key);

            await this.cache.SetObjectAsync(item);
        }

        public async Task<T> Auto<T>(string taskId, Action<T> apply)
        {
            var item = await this.Load<T>(taskId);

            apply?.Invoke(item);

            await this.Save();

            return item;
        }

        public T Unwrap<T>() => (T)(object)this.item;

        private async Task Refresh()
        {
            this.item = await this.cache.GetObjectAsync<EposCacheItem>(this.item.Key);

            if (this.item == null)
            {
                throw new EasyException(ErrorCodes.Container.Epos.EposCacheItemNotFound);
            }
        }
    }
}
