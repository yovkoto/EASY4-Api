namespace Light.Easy.Essentials.Epos.Domain.Shared
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;

    public class EposCacheItem : ICacheable
    {
        public static readonly string EposKey = "epos";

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

    public class EposDslCacheItem : EposCacheItem { }

    public class EposVfCacheItem : EposCacheItem { }
}
