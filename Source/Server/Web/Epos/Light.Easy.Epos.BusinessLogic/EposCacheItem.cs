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

    public interface IEposCacheService
    {
        Task<T> Load<T>(string taskId);

        Task Save();

        Task Save<T>(T item)
            where T : ICacheable;

        /// <summary>
        /// Will load the cached item given bey the taskId.
        /// </summary>
        /// <typeparam name="T"><see cref="T"/>.</typeparam>
        /// <param name="taskId">Order being processed.</param>
        /// <param name="apply">Modificator method.</param>
        /// <returns>Object of type <see cref="T"/> or not-found exception.</returns>
        Task<T> Auto<T>(string taskId, Action<T> apply);

        T Unwrap<T>();
    }

    public class EposCacheItem : ICacheable
    {
        public static readonly string EposKey = "epos";

        public class EposContent
        {
            private object model;

            public EposContent()
            {
            }

            public EposContent(IEposModel model)
            {
                this.Model = model;

                this.Type = model.GetType().GetShortTypeName();
            }

            /// <summary>
            /// If set to true the saga will wait till both are present.
            /// </summary>
            public bool HasPdf { get; set; }

            /// <summary>
            /// Represents the status of an epos response.
            /// </summary>
            public bool HasError { get; set; }

            public bool IsPdf { get; set; }

            /// <summary>
            /// Assembly qualisiefd name of model.
            /// </summary>
            public string Type { get; set; }

            public string Filename { get; set; }

            public object Model
            {
                get
                {
                    return this.model;
                }

                set
                {
                    this.model = value;

                    // prevent masstransit overwriting the value.
                    if (this.Type == null)
                    {
                        this.Type = this.model.GetType().GetShortTypeName();
                    }
                }
            }

            public object Unwrap()
            {
                if (string.IsNullOrEmpty(this.Type))
                {
                    throw new EasyException(ErrorCodes.Container.Epos.EposModelTypeNotConfigured);
                }

                return this.Model.ToInstance(this.Type);
            }

            public Stream GetStream()
            {
                return this.Unwrap().XmlToStream();
            }
        }

        public void Collect(EposContent data)
        {
            if (this.Responses == null)
            {
                this.Responses = new List<EposContent>();
            }

            this.Responses.Add(data);
        }

        public void Collect(EposResponseItem next) => this.Collect(next.Content);

        public bool Ready()
        {
            return this.Request.HasPdf ? this.PdfAvailable && this.XmlAvailable : this.XmlAvailable;
        }

        private bool PdfAvailable
        {
            get
            {
                if (this.Responses != null)
                {
                    return this.Responses.Where(x => x.IsPdf).Count() > 0;
                }

                return false;
            }
        }

        private bool XmlAvailable
        {
            get
            {
                if (this.Responses != null)
                {
                    return this.Responses.Where(x => !x.IsPdf).Count() > 0;
                }

                return false;
            }
        }

        /// <summary>
        /// Represents the unique epos AuftragsId.
        /// </summary>
        public string TaskId { get; set; }

        /// <summary>
        /// Will check if all necessarry responses are present even error ones.
        /// </summary>
        public bool IsDone
        {
            get
            {
                System.Diagnostics.Trace.WriteLine("IsDone for[" + (this.Request == null ? "null" : "") + "]: " + this.TaskId);

                // one has error.
                if (this.Responses?.Where(x => x.HasError).Count() > 0)
                {
                    return true;
                }

                // pdf is there and one xml aswell.
                if (this.Request != null && this.Request.HasPdf && this.Responses?.Where(x => x.IsPdf).Count() > 0)
                {
                    return this.Responses?.Where(x => !x.IsPdf).Count() > 0;
                }

                // one xml expected and present.
                if (this.Request != null && !this.Request.HasPdf && this.Responses?.Where(x => !x.IsPdf).Count() > 0)
                {
                    return true;
                }

                return false;
            }
        }

        /// <summary>
        /// Represents the OC which caused this item.
        /// </summary>
        public Guid OperationId { get; set; }

        public EposContent Request { get; set; }

        /// <summary>
        /// Will hold all responses collected to a single taskId.
        /// </summary>
        public List<EposContent> Responses { get; set; }

        public string Key => $"{EposCacheItem.EposKey}:item#{this.TaskId}";
    }

    public class EposRequestItem : EposCacheItem
    {
    }

    /// <summary>
    /// Used to notify that some data was received and stored inside cache.
    /// </summary>
    public class EposResponseNotify : EposCacheItem { }

    public class EposResponseItem : EposCacheItem
    {
        public EposContent Content { get; set; }
    }

    public class EposDoneItem : EposCacheItem
    {
    }
}
